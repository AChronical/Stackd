using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Stackd.Entities;
using Stackd.Models;
using Stackd.Services;
using System.Security.Claims;

namespace Stackd.Operations.Controllers
{
    /// <summary>
    /// Anica Janjic 991799177 - Ticket, Project and User information
    /// </summary>
    [Route("Stackd")]
    public class StackdController : Controller
    {
        /// <summary>
        /// This creates the reference to the ticket service class (dependency injection)
        /// </summary>
        private ITicketServices _ticketServices;

        /// <summary>
        /// This creates the reference to the user service class (dependency injection)
        /// </summary>
        private IUserServices _userServices;

        /// <summary>
        /// This creates the reference to the project service class (dependency injection)
        /// </summary>
        private IProjectServices _projectServices;

        /// <summary>
        /// AC 991786295 - component and review services (dependency injection)
        /// </summary>
        private IComponentServices _componentServices;
        /// <summary>
        /// AC 991786295 - review data for Discover and the component page (dependency injection).
        /// </summary>
        private IReviewServices _reviewServices;

        /// <summary>
        /// constructor to pass all the services classes implementations
        /// </summary>
        public StackdController(ITicketServices ticketServices, IUserServices userServices,
            IComponentServices componentServices, IReviewServices reviewServices, IProjectServices projectServices)
        {
            _ticketServices = ticketServices;
            _userServices = userServices;
            _componentServices = componentServices;
            _reviewServices = reviewServices;
            _projectServices = projectServices;
        }

        //AC 991786295 - Discover (search) and Component pages:

        /// <summary>
        /// Author: AC 991786295
        /// how many cards "Load more" adds each time
        /// </summary>
        private const int PageSize = 100;

        /// <summary>
        /// Author: AC 991786295
        /// the search page. Every filter comes from the URL query string, e.g.
        /// /Stackd/Discover?q=python&amp;types=Language&amp;tags=3&amp;tags=7&amp;all=true&amp;sort=score_desc&amp;ignoreUnreviewed=true&amp;show=200
        /// </summary>
        [HttpGet("Discover")]
        public IActionResult Discover(string? q, List<string> types, List<int> tags, bool all = false,
            string? sort = null, bool ignoreUnreviewed = false, int show = PageSize)
        {
            //default sort: relevance when there is text, popular when there isn't
            if (string.IsNullOrWhiteSpace(sort))
            {
                sort = string.IsNullOrWhiteSpace(q) ? "popular" : "relevance";
            }
            if (show < PageSize)
            {
                show = PageSize;
            }

            var result = _componentServices.SearchComponents(q, types, tags, all, sort, ignoreUnreviewed, show);
            var tagsByComponent = _componentServices.GetTagsForComponents(result.Components.Select(c => c.Id));
            var ratingsByComponent = _reviewServices.GetAverageRatings(result.Components.Select(c => c.Id));

            var model = new DiscoverViewModel
            {
                Query = q,
                SelectedTypes = types,
                SelectedTagIds = tags,
                MatchAllTags = all,
                Sort = sort,
                IgnoreUnreviewed = ignoreUnreviewed,
                Show = show,
                AllTypes = _componentServices.GetComponentTypes().ToList(),
                AllTags = _componentServices.GetAllTags().ToList(),
                TotalCount = result.TotalCount,
                Results = result.Components
                    .Select(c => BuildCard<ComponentCardViewModel>(c, tagsByComponent, ratingsByComponent))
                    .ToList()
            };

            return View("Discover", model);   //named, because AskLlm reuses this action to show validation errors
        }

        /// <summary>
        /// Author: AC 991786295
        /// "Ask an LLM": the panel's form posts the project description here. The service sends it to Gemini with
        /// every component's id, name and description, and the suggestions replace the search results on reload.
        /// nothing is saved: leaving the page loses them.
        /// </summary>
        [HttpPost("Discover")]
        public async Task<IActionResult> AskLlm(
            [Required(ErrorMessage = "Describe the project you want to make.")]
            [StringLength(2000, ErrorMessage = "Keep the description under 2000 characters.")] string description)
        {
            //an empty or huge description would waste a Gemini call, so show the normal page with the error instead
            if (!ModelState.IsValid)
            {
                return Discover(null, new List<string>(), new List<int>());
            }

            var model = new DiscoverViewModel
            {
                AllTypes = _componentServices.GetComponentTypes().ToList(),
                AllTags = _componentServices.GetAllTags().ToList(),
                AskDescription = description
            };

            var approaches = await _componentServices.SuggestStacksAsync(description);

            //the suggested cards show tags and scores like normal cards, so load those for every picked component at once
            var pickedIds = approaches.SelectMany(a => a.Components).Select(p => p.Component.Id).Distinct().ToList();
            var tagsByComponent = _componentServices.GetTagsForComponents(pickedIds);
            var ratingsByComponent = _reviewServices.GetAverageRatings(pickedIds);

            model.Suggestions = approaches.Select(a => new ApproachViewModel
            {
                Summary = a.Summary,
                Cards = a.Components.Select(p =>
                {
                    //same card-filling code as Discover's results, then the subclass adds its own field
                    var card = BuildCard<SuggestedCardViewModel>(p.Component, tagsByComponent, ratingsByComponent);
                    card.Reason = p.Reason;
                    return card;
                }).ToList()
            }).ToList();

            return View("Discover", model);
        }

        /// <summary>
        /// Author: AC 991786295
        /// Fills in a component card (the component, its short tag labels and its average score).
        /// Generic so both ComponentCardViewModel and its subclass SuggestedCardViewModel reuse this code.
        /// </summary>
        /// <typeparam name="TCard">The card class to create: ComponentCardViewModel or a subclass of it.</typeparam>
        /// <param name="component">The component the card shows.</param>
        /// <param name="tagsByComponent">Tags of the components being shown, keyed by component id.</param>
        /// <param name="ratingsByComponent">Average scores of the components being shown, keyed by component id.</param>
        /// <returns>The filled-in card.</returns>
        private static TCard BuildCard<TCard>(Component component, Dictionary<int, List<Tag>> tagsByComponent,
            Dictionary<int, double> ratingsByComponent) where TCard : ComponentCardViewModel, new()
        {
            return new TCard
            {
                Component = component,
                //cards show the tag without its "Category:" part
                TagLabels = tagsByComponent.GetValueOrDefault(component.Id, new List<Tag>())
                    .Select(t => ComponentCardViewModel.ShortTagName(t.Name))
                    .ToList(),
                AverageRating = ratingsByComponent.TryGetValue(component.Id, out var rating) ? rating : null
            };
        }

        /// <summary>
        /// Author: AC 991786295
        /// the component page, e.g. /Stackd/Component/16
        /// </summary>
        [HttpGet("Component/{id:int}")]
        public IActionResult ComponentView(int id)
        {
            var component = _componentServices.GetComponentById(id);
            if (component == null)
            {
                Response.StatusCode = 404;
                return View("ComponentNotFound");
            }

            var prosCons = _componentServices.GetProsCons(id).ToList();
            var model = new ComponentDetailsViewModel
            {
                Component = component,
                Pros = prosCons.Where(p => p.IsPro).ToList(),
                Cons = prosCons.Where(p => !p.IsPro).ToList(),
                Links = _componentServices.GetLinks(id).ToList(),
                Tags = _componentServices.GetTags(id).ToList(),
                Dependencies = _componentServices.GetDependencies(id).ToList(),
                UsedBy = _componentServices.GetDependents(id).ToList(),
                Reviews = _reviewServices.GetReviewsForComponent(id).ToList()
            };

            return View(model);
        }

        /// <summary>
        /// Anica Janjic 991799177: everything below belongs to Anica work
        /// This is the ticket portion:
        /// this is used to fetch the ticket data from service class and pass to the ShowTickets page
        /// </summary>
        [HttpGet("ShowTickets")]
        [HttpGet("TicketList")]
        public IActionResult ShowTickets()
        {
            return View(_ticketServices.GetTickets());
        }

        /// <summary>
        /// this is used to display the empty create ticket form
        /// </summary>
        [HttpGet("CreateTicket")]
        [HttpGet("NewTicket")]
        public IActionResult AddTicket()
        {
            return View();
        }

        /// <summary>
        /// This is used to post the information submitted from the ticket form into the database and display it
        /// </summary>
        [HttpPost("CreateTicket")]
        [HttpPost("NewTicket")]
        public IActionResult AddTicket(Ticket ticket)
        {
            //this is used to confirm the user is logged in before allowing user to submit ticket 
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            //this is used to reload the form if there is a null value
            if (ticket == null)
            {
                return View(new Ticket());
            }

            //This is used to verify the user is logged in and then grab their UserId and save it onto the ticket
            ticket.UserId = userId.Value;            
            //this is used to ensure there is no UserId error that arises as it is not meant to be inputted
            ModelState.Remove(nameof(Ticket.UserId));

            //checks all the validation rules for the ticket form passed
            if (ModelState.IsValid)
            {
                //adds and saves the new ticket data to the service class and displays it into the ShowTickets page
                _ticketServices.AddTicket(ticket);
                return RedirectToAction("ShowTickets");
            }

            return View(ticket);
        }

        /// <summary>
        /// This is the user portion:
        /// this is used to display the users profile page
        /// </summary>
        [HttpGet("ProfilePage")]
        [HttpGet("UserProfile")]
        public IActionResult Profile()
        {
            //this is used to confirm the user is logged in before displaying information
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            //fetches the user record from the service layer
            var user = _userServices.GetUserById(userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            //loads the projects to the profile page for the user currently logged in
            user.Projects = _projectServices.GetProjectsByUserId(userId.Value).ToList();
            return View("ProfilePage",user);
        }

        /// <summary>
        /// this is used to display the users profile page prior to update changes
        /// </summary>
        [HttpGet("UpdateUser")]
        public IActionResult Update()
        {
            //this is used to confirm the user is logged in before displaying information
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            //fetches the user record from the service layer
            var user = _userServices.GetUserById(userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View("UpdateUser", user);   //AC: the view file is UpdateUser.cshtml, not Update.cshtml
        }

        /// <summary>
        /// this is used to save the updated profile information and redirect back to the profile page
        /// </summary>
        [HttpPost("UpdateUser")]
        public IActionResult Update(User updatedUser)
        {
            //this is used to confirm the user is logged in before displaying information
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            //this is used to ensure there is no UserId error that arises as it is not meant to be inputted
            //I needed to implement 'Stackd.Entities' as User already exists as a method within the system, i needed to specify to use my class
            updatedUser.UserId = userId.Value;
            ModelState.Remove(nameof(Stackd.Entities.User.UserId));

            //this is uses to ensure all validation rules have passed 
            if (ModelState.IsValid)
            {
                //updates the user in the database and then redirects to the profile page
                _userServices.UpdateUser(updatedUser);
                return RedirectToAction("Profile");
            }

            return View("UpdateUser", updatedUser);
        }

        /// <summary>
        /// this is used to display the login page to access profile page
        /// </summary>
        [HttpGet("Login")]
        [HttpGet("SignIn")]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// this is used to allow users to login and verify if the login is correct by User Id
        /// </summary>
        [HttpPost("Login")]
        [HttpPost("SignIn")]
        public IActionResult Login(string email, string password)
        {
            //this is used to check that both email and password were entered for login
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "Email and password are required.");
                //I needed to implement 'Stackd.Entities' as User already exists as a method within the system, i needed to specify to use my class
                return View("Login", new Stackd.Entities.User { Email = email });
            }

            //this is used to verify the users through the service class
            var user = _userServices.Login(email, password);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View("Login", new Stackd.Entities.User { Email = email });
            }

            //this is used to save the user and ensure they remain logged in and then directs to profile page
            HttpContext.Session.SetInt32("UserId", user.UserId);
            return RedirectToAction("ProfilePage");
        }

        /// <summary>
        /// this is used to display the empty create ticket form
        /// </summary>
        [HttpGet("Register")]
        [HttpGet("SignUp")]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// This is used to post the information submitted from the registration form into the database and display it
        /// </summary>
        [HttpPost("Register")]
        [HttpPost("SignUp")]
        public IActionResult Register(User user)
        {
            //this is used to ensure there is no UserId error that arises as it is not meant to be inputted
            //I needed to implement 'Stackd.Entities' as User already exists as a method within the system, i needed to specify to use my class
            ModelState.Remove(nameof(Stackd.Entities.User.UserId));

            //checks all the validation rules for the registration form passed
            if (ModelState.IsValid)
            {
                //adds and saves the new user data through the service class and redirects to Profile page
                _userServices.Register(user);
                return RedirectToAction("ProfilePage");
            }

            return View(user);
        }

        /// <summary>
        /// this is used to display the empty add project form for the user
        /// </summary>
        [HttpGet("AddProject")]
        public IActionResult AddProject()
        {
            //this to ensure the user is logged in before they can submit a project to their profile
            //if not logged in, then redirects to login
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login");
            }

            return View(new Project());
        }

        /// <summary>
        /// This is used to post the project submitted from the user into the database and display in the profile page
        /// </summary>
        [HttpPost("AddProject")]
        public IActionResult AddProject(Project project)
        {
            //this to ensure the user is logged in before they can submit a project to their profile
            //if not logged in, then redirects to login
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            //this is to ensure we attach the new added project to the logged in user
            //then it is adding the project and displaying it to the profile page
            project.UserId = userId.Value;
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                _projectServices.AddProject(project);
                return RedirectToAction("ProfilePage");
            }

            return View(project);
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using Stackd.Models;
using Stackd.Services;
using System.Diagnostics;

namespace Stackd.Controllers
{
    /// <summary>
    /// Author: AC 991786295
    /// Handles the welcome page, the privacy page and the error page.
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// AC 991786295 - services the welcome page reads from (dependency injection)
        /// </summary>
        private IComponentServices _componentServices;
        /// <summary>
        /// Review data for the welcome page stats and latest reviews.
        /// </summary>
        private IReviewServices _reviewServices;
        /// <summary>
        /// Project data for the welcome page's recent projects.
        /// </summary>
        private IProjectServices _projectServices;

        /// <summary>
        /// Constructor injection of the services the welcome page reads from.
        /// </summary>
        public HomeController(IComponentServices componentServices, IReviewServices reviewServices, IProjectServices projectServices)
        {
            _componentServices = componentServices;
            _reviewServices = reviewServices;
            _projectServices = projectServices;
        }

        /// <summary>
        /// AC 991786295 - welcome page: hero logos, stats, top rated, latest reviews, recent projects
        /// </summary>
        public IActionResult Index()
        {
            var components = _componentServices.GetComponents().ToList();
            var projects = _projectServices.GetProjects().ToList();

            //top 4 by average score, skipping components nobody has reviewed
            var top = _componentServices.SearchComponents(null, new List<string>(), new List<int>(), false, "score_desc", true, 4).Components;
            var tags = _componentServices.GetTagsForComponents(top.Select(c => c.Id));
            var ratings = _reviewServices.GetAverageRatings(top.Select(c => c.Id));

            var model = new HomeViewModel
            {
                Logos = components,
                ComponentCount = components.Count,
                ReviewCount = _reviewServices.GetReviewCount(),
                TagCount = _componentServices.GetAllTags().Count(),
                ProjectCount = projects.Count,
                TopRated = top.Select(c => new ComponentCardViewModel
                {
                    Component = c,
                    TagLabels = tags.GetValueOrDefault(c.Id, new()).Select(t => ComponentCardViewModel.ShortTagName(t.Name)).ToList(),
                    AverageRating = ratings.TryGetValue(c.Id, out var rating) ? rating : null
                }).ToList(),
                LatestReviews = _reviewServices.GetLatestReviews(3).ToList(),
                RecentProjects = projects.OrderByDescending(p => p.ProjectId).Take(3).ToList()
            };

            return View(model);
        }

        /// <summary>
        /// Shows the privacy page.
        /// </summary>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Shows the error page with the current request id.
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

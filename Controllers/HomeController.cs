using Microsoft.AspNetCore.Mvc;
using Stackd.Models;
using Stackd.Services;
using System.Diagnostics;

namespace Stackd.Controllers
{
    public class HomeController : Controller
    {
        //AC 991786295 - services the welcome page reads from (dependency injection)
        private IComponentServices _componentServices;
        private IReviewServices _reviewServices;
        private IProjectServices _projectServices;

        public HomeController(IComponentServices componentServices, IReviewServices reviewServices, IProjectServices projectServices)
        {
            _componentServices = componentServices;
            _reviewServices = reviewServices;
            _projectServices = projectServices;
        }

        //AC 991786295 - welcome page: hero logos, stats, top rated, latest reviews, recent projects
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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

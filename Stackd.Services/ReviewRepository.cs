using Microsoft.EntityFrameworkCore;
using Stackd.Entities;

namespace Stackd.Services
{
    /// <summary>
    /// AC 991786295
    /// implements the review methods called by the controller, so the controller never touches the database directly.
    /// </summary>
    public class ReviewRepository : IReviewServices
    {
        /// <summary>
        /// holds the database context
        /// </summary>
        private readonly StackdDb _context;

        /// <summary>
        /// constructor injection of the database context
        /// </summary>
        public ReviewRepository(StackdDb context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns a component's reviews, newest first.
        /// </summary>
        public IEnumerable<Review> GetReviewsForComponent(int componentId)
        {
            return _context.Reviews
                .Where(r => r.ComponentId == componentId)
                .OrderByDescending(r => r.Date)
                .ToList();
        }

        /// <summary>
        /// Returns the average rating of each given component; unreviewed components are left out.
        /// </summary>
        public Dictionary<int, double> GetAverageRatings(IEnumerable<int> componentIds)
        {
            var ids = componentIds.ToList();
            return _context.Reviews
                .Where(r => r.ComponentId != null && ids.Contains(r.ComponentId.Value))
                .GroupBy(r => r.ComponentId!.Value)
                .ToDictionary(g => g.Key, g => g.Average(r => r.Rating));
        }

        /// <summary>
        /// Returns the newest component reviews with their component loaded, for the welcome page.
        /// </summary>
        public IEnumerable<Review> GetLatestReviews(int count)
        {
            return _context.Reviews
                .Include(r => r.Component)
                .Where(r => r.ComponentId != null)
                .OrderByDescending(r => r.Date)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Returns how many reviews exist.
        /// </summary>
        public int GetReviewCount()
        {
            return _context.Reviews.Count();
        }
    }
}

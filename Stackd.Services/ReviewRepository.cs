using Microsoft.EntityFrameworkCore;
using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //implements the review methods called by the controller, so the controller never touches the database directly.
    public class ReviewRepository : IReviewServices
    {
        //holds the database context
        private readonly StackdDb _context;

        //constructor injection of the database context
        public ReviewRepository(StackdDb context)
        {
            _context = context;
        }

        public IEnumerable<Review> GetReviewsForComponent(int componentId)
        {
            return _context.Reviews
                .Where(r => r.ComponentId == componentId)
                .OrderByDescending(r => r.Date)
                .ToList();
        }

        public Dictionary<int, double> GetAverageRatings(IEnumerable<int> componentIds)
        {
            var ids = componentIds.ToList();
            return _context.Reviews
                .Where(r => r.ComponentId != null && ids.Contains(r.ComponentId.Value))
                .GroupBy(r => r.ComponentId!.Value)
                .ToDictionary(g => g.Key, g => g.Average(r => r.Rating));
        }

        public IEnumerable<Review> GetLatestReviews(int count)
        {
            return _context.Reviews
                .Include(r => r.Component)
                .Where(r => r.ComponentId != null)
                .OrderByDescending(r => r.Date)
                .Take(count)
                .ToList();
        }

        public int GetReviewCount()
        {
            return _context.Reviews.Count();
        }
    }
}

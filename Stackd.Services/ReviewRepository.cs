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
    }
}

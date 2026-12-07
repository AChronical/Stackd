using Stackd.Entities;

namespace Stackd.Services
{
    /// <summary>
    /// AC 991786295
    /// this is used to specify what methods exist for the review feature (read-only for now)
    /// </summary>
    public interface IReviewServices
    {
        /// <summary>
        /// returns the reviews of one component, newest first
        /// </summary>
        IEnumerable<Review> GetReviewsForComponent(int componentId);

        /// <summary>
        /// returns the average rating of each of the given components (components with no reviews are left out)
        /// </summary>
        Dictionary<int, double> GetAverageRatings(IEnumerable<int> componentIds);

        /// <summary>
        /// returns the newest component reviews, with their component loaded (for the home page)
        /// </summary>
        IEnumerable<Review> GetLatestReviews(int count);

        /// <summary>
        /// returns how many reviews exist
        /// </summary>
        int GetReviewCount();
    }
}

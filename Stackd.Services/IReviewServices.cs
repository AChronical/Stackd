using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //this is used to specify what methods exist for the review feature (read-only for now)
    public interface IReviewServices
    {
        //returns the reviews of one component, newest first
        IEnumerable<Review> GetReviewsForComponent(int componentId);

        //returns the average rating of each of the given components (components with no reviews are left out)
        Dictionary<int, double> GetAverageRatings(IEnumerable<int> componentIds);

        //returns the newest component reviews, with their component loaded (for the home page)
        IEnumerable<Review> GetLatestReviews(int count);

        //returns how many reviews exist
        int GetReviewCount();
    }
}

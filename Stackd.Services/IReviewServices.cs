using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //this is used to specify what methods exist for the review feature (read-only for now)
    public interface IReviewServices
    {
        //returns the reviews of one component, newest first
        IEnumerable<Review> GetReviewsForComponent(int componentId);
    }
}

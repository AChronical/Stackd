using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //this is used to specify what methods exist for the component feature (read-only for now)
    public interface IComponentServices
    {
        //returns every component
        IEnumerable<Component> GetComponents();

        //returns one component, or null if the id doesn't exist
        Component? GetComponentById(int componentId);

        //returns the pros and cons of a component (check IsPro to tell them apart)
        IEnumerable<ComponentProCon> GetProsCons(int componentId);

        //returns the documentation and popular project links of a component (check LinkType)
        IEnumerable<ComponentLink> GetLinks(int componentId);

        //returns the tags a component has
        IEnumerable<Tag> GetTags(int componentId);

        //returns the components that this component depends on
        IEnumerable<Component> GetDependencies(int componentId);

        //returns every tag
        IEnumerable<Tag> GetAllTags();
    }
}

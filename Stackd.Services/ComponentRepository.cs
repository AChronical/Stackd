using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //implements the component methods called by the controller, so the controller never touches the database directly.
    //each list (pros/cons, links, tags, dependencies) is its own query by ComponentId.
    public class ComponentRepository : IComponentServices
    {
        //holds the database context
        private readonly StackdDb _context;

        //constructor injection of the database context
        public ComponentRepository(StackdDb context)
        {
            _context = context;
        }

        public IEnumerable<Component> GetComponents()
        {
            return _context.Components.OrderBy(c => c.Name).ToList();
        }

        public Component? GetComponentById(int componentId)
        {
            return _context.Components.FirstOrDefault(c => c.Id == componentId);
        }

        public IEnumerable<ComponentProCon> GetProsCons(int componentId)
        {
            return _context.ComponentProCons.Where(p => p.ComponentId == componentId).ToList();
        }

        public IEnumerable<ComponentLink> GetLinks(int componentId)
        {
            return _context.ComponentLinks.Where(l => l.ComponentId == componentId).ToList();
        }

        public IEnumerable<Tag> GetTags(int componentId)
        {
            //go through the ComponentTag link table to reach the shared Tag rows
            return _context.ComponentTags
                .Where(ct => ct.ComponentId == componentId)
                .Select(ct => ct.Tag!)
                .ToList();
        }

        public IEnumerable<Component> GetDependencies(int componentId)
        {
            //go through the ComponentDependency table to reach the components it depends on
            return _context.ComponentDependencies
                .Where(d => d.ComponentId == componentId)
                .Select(d => d.DependsOnComponent!)
                .ToList();
        }

        public IEnumerable<Tag> GetAllTags()
        {
            return _context.Tags.OrderBy(t => t.Name).ToList();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowTrack.Domain.Entities.Common
{
    public abstract class Entity
    {
        protected Guid Id {get;set;}
        protected DateTime? CreatesAt {get;set;}
        protected DateTime? UpdateAt {get;set;}

        protected Entity() { Id = Guid.NewGuid(); CreatesAt = DateTime.UtcNow; }
        protected void MarkAsUpdated() { UpdateAt = DateTime.UtcNow; }
    }
}

using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Events
{
    public class UserUpgradedToVipEvent: IDomainEvent
    {
        public UserUpgradedToVipEvent(Guid userId)
        {
            
        }

        Guid IDomainEvent.Id => throw new NotImplementedException();

        DateTime IDomainEvent.OccurredOn => throw new NotImplementedException();
    }
}

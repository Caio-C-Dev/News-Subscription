using News.Domain.Entities;
using News.Domain.Enums;

namespace News.Application.Interface
{
    public interface ISubscriptionService
    {
        void CreateSubscription(Guid userId, PlanType plan);
       
    }
}

using News.Domain.Entities;

namespace News.Infra.Repositories
{
    public interface ISubscriptionRepository
    {
        Subscription GetActiveByUser(Guid userId);
        void Add(Subscription subscription);
    }
}

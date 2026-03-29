using News.Domain.Entities;

namespace News.Infra.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly List<Subscription> _subscriptions = new();

        public Subscription GetActiveByUser(Guid userId)
        {
            return _subscriptions.FirstOrDefault(s => s.UserId == userId && s.IsActive());
        }

        public void Add(Subscription subscription)
        {
            _subscriptions.Add(subscription);
        }
    }
}

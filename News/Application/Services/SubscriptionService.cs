using News.Application.Interface;
using News.Domain.Entities;
using News.Domain.Enums;
using News.Infra.Repositories;

namespace News.Application.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly ISubscriptionRepository _repository;

        public SubscriptionService(ISubscriptionRepository repository)
        {
            _repository = repository;
        }

        public void CreateSubscription(Guid userId, PlanType plan)
        {
            var active = _repository.GetActiveByUser(userId);

            if (active != null)
                throw new InvalidOperationException("User already has an active subscription.");

            var subscription = Subscription.Create(userId, plan);

            _repository.Add(subscription);
        }

    }
}

using News.Application.Services;
using News.Domain.Entities;
using News.Domain.Enums;
using News.Infra.Repositories;

namespace News.Tests
{
    public class SubscriptionTests
    {
        [Fact]
        public void Create_MonthlyPlan_ShouldSetEndDatePlusOneMonth()
        {
            var userId = Guid.NewGuid();
            var subscription = Subscription.Create(userId, PlanType.Monthly);

            Assert.Equal(userId, subscription.UserId);
            Assert.Equal(PlanType.Monthly, subscription.Plan);
            Assert.False(subscription.IsCanceled);

            Assert.True(subscription.EndDate > subscription.StartDate);

            Assert.True(
                subscription.EndDate >= subscription.StartDate.AddMonths(1).AddSeconds(-1) &&
                subscription.EndDate <= subscription.StartDate.AddMonths(1).AddSeconds(1)
            );
        }

        [Fact]
        public void Create_YeralyPlan_ShouldSetEndDatePlusOneYear()
        {
            var userId = Guid.NewGuid();
            var subscription = Subscription.Create(userId, PlanType.Yearly);

            Assert.Equal(userId, subscription.UserId);
            Assert.Equal(PlanType.Yearly, subscription.Plan);


            Assert.Equal(subscription.StartDate.AddYears(1), subscription.EndDate);
        }

        [Fact]
        public void Should_Create_Subscription_When_User_Has_None()
        {
            var repository = new SubscriptionRepository();
            var service = new SubscriptionService(repository);

            var userId = Guid.NewGuid();
            service.CreateSubscription(userId, PlanType.Monthly);

            var active = repository.GetActiveByUser(userId);

            Assert.NotNull(active);
            Assert.Equal(userId, active.UserId);
        }

        [Fact]
        public void Should_Not_Create_Subscription_When_User_Already_Has_Active_One()
        {
            var repository = new SubscriptionRepository();
            var service = new SubscriptionService(repository);
            var userId = Guid.NewGuid();
            service.CreateSubscription(userId, PlanType.Monthly);

            Assert.Throws<InvalidOperationException>(() => service.CreateSubscription(userId, PlanType.Monthly));
        }
    }

}

using News.Domain.Enums;

namespace News.Domain.Entities
{
    public class Subscription
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCanceled { get; set; }
        public PlanType Plan { get; set; }

        public bool IsActive()
        {
            return DateTime.Now <= EndDate;
        }

        public static Subscription Create(Guid userId, PlanType plan)
        {
            var start = DateTime.Now;
            
            DateTime end;

            if (plan == PlanType.Monthly)
                end = start.AddMonths(1);
            else 
                end = start.AddYears(1);

            return new Subscription
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Plan = plan,
                StartDate = start,
                EndDate = end,
                IsCanceled = false
            };
        }
    }
}

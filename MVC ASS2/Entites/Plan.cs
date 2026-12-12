namespace MVC_ASS2.Entites
{
    public class Plan : BaseEntity

    {
        public string Name { get; set; }

        public string? Description { get; set; }

        public int DurationDays { get; set; }

       public decimal Price { get; set; }

       public bool IsActive { get; set; }

         public ICollection<Membership> PlanSubscriptions { get; set; } = null!;
    }
}

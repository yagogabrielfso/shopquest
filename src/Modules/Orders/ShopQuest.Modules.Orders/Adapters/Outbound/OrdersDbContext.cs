namespace ShopQuest.Modules.Orders.Adapters.Outbound;

using Microsoft.EntityFrameworkCore;

using ShopQuest.Modules.Orders.Domain;

public sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(OrdersModule.Schema);
        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(x => x.Id);
            e.Ignore(x => x.Total);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            e.OwnsMany(x => x.Lines, l =>
            {
                l.WithOwner().HasForeignKey("OrderId");
                l.Property<int>("Id");
                l.HasKey("Id");
                l.Ignore(x => x.LineTotal);
                l.Property(x => x.UnitPrice).HasPrecision(18, 2);
            });
            e.Navigation(x => x.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
        });
    }
}

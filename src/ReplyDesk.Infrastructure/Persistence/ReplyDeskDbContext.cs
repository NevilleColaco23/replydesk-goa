using Microsoft.EntityFrameworkCore;
using ReplyDesk.Domain;

namespace ReplyDesk.Infrastructure.Persistence;

public sealed class ReplyDeskDbContext(DbContextOptions<ReplyDeskDbContext> options) : DbContext(options)
{
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<GuestMessage> Messages => Set<GuestMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Business>(business =>
        {
            business.Property(b => b.Id).HasMaxLength(50);
            business.Property(b => b.Name).HasMaxLength(200);
            business.Property(b => b.Village).HasMaxLength(100);
            business.Property(b => b.Currency).HasMaxLength(3).IsFixedLength();

            business.OwnsMany(b => b.Rooms, room =>
            {
                room.ToTable("RoomTypes");
                room.WithOwner().HasForeignKey("BusinessId");
                room.HasKey("BusinessId", nameof(RoomType.Code));
                room.Property(r => r.Code).HasMaxLength(50);
                room.Property(r => r.Name).HasMaxLength(100);

                room.OwnsMany(r => r.Rates, rate =>
                {
                    rate.ToTable("SeasonRates");
                    rate.WithOwner().HasForeignKey("BusinessId", "RoomTypeCode");
                    rate.HasKey("BusinessId", "RoomTypeCode", nameof(SeasonRate.Season));
                    rate.Property(r => r.Season).HasConversion<string>().HasMaxLength(20);
                    rate.Property(r => r.PricePerNight).HasPrecision(10, 2);
                });
            });
        });

        modelBuilder.Entity<GuestMessage>(message =>
        {
            message.Property(m => m.Id).ValueGeneratedNever();
            message.Property(m => m.GuestName).HasMaxLength(100);
            message.Property(m => m.Text).HasMaxLength(2000);
            message.Property(m => m.DraftText).HasMaxLength(2000);
            message.Property(m => m.ReplyText).HasMaxLength(2000);
            // SQL Server changes this value on every update, so two people can't both change the same version.
            message.Property<byte[]>("Version").IsRowVersion();
            message.Property(m => m.Status).HasConversion<string>().HasMaxLength(20);
            message.HasOne<Business>().WithMany().HasForeignKey(m => m.BusinessId).OnDelete(DeleteBehavior.Restrict);
            message.HasIndex(m => new { m.BusinessId, m.ReceivedAt }).IsDescending(false, true);
        });
    }
}

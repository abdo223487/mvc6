using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.HasOne(m => m.Plan).WithMany(p => p.PlanSubscriptions).HasForeignKey(m => m.PlanId);

            builder.HasOne(m => m.Member).WithMany(m => m.MemberSubscriptions).HasForeignKey(m => m.MemberId);
        }
    }
}

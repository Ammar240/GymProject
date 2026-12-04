using Gym.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.Configuations;

public class MemberPlanConfiguration : IEntityTypeConfiguration<MemberPlan>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<MemberPlan> builder)
    {
        builder.ToTable("Memberships");
       // builder.HasKey(mp => new {mp.MemberId, mp.PlanId });
        builder.HasKey(mp => mp.Id);

        builder.HasOne(mp => mp.Member)
               .WithMany(m => m.Plans)
               .HasForeignKey(m => m.MemberId);

        builder.HasOne(mp => mp.Plan)
               .WithMany(p => p.Members)
               .HasForeignKey(mp => mp.PlanId);

        builder.Property(mp => mp.CratedAt).HasDefaultValueSql("GETDATE()");

        builder.Ignore(mp => mp.Status);
       
    }
}

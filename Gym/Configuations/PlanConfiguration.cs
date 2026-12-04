using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configuations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("Plans");
        builder.HasKey(P => P.Id);

        builder.Property(P => P.CratedAt).HasDefaultValueSql("GetDAte()");

        builder.ToTable(T =>
        {
            T.HasCheckConstraint("ck_DurationDaysConstraint", "DurationDays between 1 and 365");
        });
    }
}

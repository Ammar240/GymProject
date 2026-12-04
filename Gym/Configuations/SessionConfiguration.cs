using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configuations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions");
        builder.HasKey(S => S.Id);

        builder.Property(S => S.CratedAt).HasDefaultValueSql("GetDate()");

        builder.ToTable(T =>
        {
            T.HasCheckConstraint("ck_CapacityConstraint", "Capacity between 1 and 25");
            T.HasCheckConstraint("ck_EndDateConstraint", "EndDate > StartDate");
        });
    }
}

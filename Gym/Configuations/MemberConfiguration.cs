using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configuations;

public class MemberConfiguration : GymUserConfiguration<Member> , IEntityTypeConfiguration<Member>
{
    public new void Configure(EntityTypeBuilder<Member> builder)
    {
        base.Configure(builder);

        builder.ToTable("Members");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.CratedAt)
               .HasColumnName("JoinDate")
               .HasDefaultValueSql("GetDate()");
    }
}

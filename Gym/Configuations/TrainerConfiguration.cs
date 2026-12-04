using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configuations;

public class TrainerConfiguration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
{
    public new void Configure(EntityTypeBuilder<Trainer> builder)
    {
        base.Configure(builder);

        builder.ToTable("Trainers");
        builder.HasKey(T => T.Id);

        builder.Property(T => T.CratedAt)
               .HasColumnName("HireDate")
               .HasDefaultValueSql("GetDate()");

        builder.HasMany(T => T.Sessions)
               .WithOne(S => S.Trainer)
               .HasForeignKey(S => S.TrainerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

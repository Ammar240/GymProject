using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configuations;

public abstract class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(u => u.Name).HasColumnType("varchar(50)");
        builder.Property(u => u.Email).HasColumnType("varchar(100)");
        builder.Property(u => u.Phone).HasColumnType("varchar(11)");
        builder.ComplexProperty(u => u.Address);
        //builder.OwnsOne(u => u.Address);

        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.Phone).IsUnique();

        builder.ToTable(x =>
        {
            x.HasCheckConstraint("ck_EmailConstraint", "Email Like '_%@_%._%'");
            x.HasCheckConstraint("ck_PhoneConstraint", "Len(Phone) = 11 and (Phone Like '010%' or Phone Like '011%' or Phone Like '012%' or Phone Like '015%')");

        });
    }
}

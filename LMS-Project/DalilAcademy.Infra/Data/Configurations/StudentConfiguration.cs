
using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DalilAcademy.Infra.Data.Configurations;

public class StudentConfiguration
    : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.Id);
        builder
        .HasOne(s => s.User)
        .WithOne()
        .HasForeignKey<Student>(s => s.UserId);

        builder
            .HasIndex(s => s.UserId)
            .IsUnique();

        builder.Property(s => s.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.HasIndex(s => s.Email)
            .IsUnique();
    }
}

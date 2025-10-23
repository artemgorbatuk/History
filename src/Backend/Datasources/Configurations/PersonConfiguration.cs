using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Datasources.Models;

namespace Datasources.Configurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.BirthDate)
                .HasColumnType("date");

            builder.Property(p => p.DeathDate)
                .HasColumnType("date");

            builder.Property(p => p.BirthPlace)
                .HasMaxLength(300);

            builder.Property(p => p.Biography)
                .HasColumnType("text");

            builder.Property(p => p.PhotoUrl)
                .HasMaxLength(500);

            builder.ToTable("Persons");
        }
    }
}

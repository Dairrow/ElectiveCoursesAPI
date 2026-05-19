using ElectiveCourses.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectiveCourses.Repositories.Data.Configurations
{
    public class CourseImageConfiguration : IEntityTypeConfiguration<CourseImage>
    {
        public void Configure(EntityTypeBuilder<CourseImage> builder)
        {
            builder.ToTable("CourseImages");

            builder.HasKey(ci => ci.Id);
            builder.Property(ci => ci.Id).UseIdentityColumn();

            builder.Property(ci => ci.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(ci => ci.StoredPath)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(ci => ci.ContentType)
                .HasMaxLength(100);

            builder.Property(ci => ci.FileSize)
                .IsRequired();
        }
    }
}
using feane.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace feane.Configurations
{
    public class BurgerConfiguration : IEntityTypeConfiguration<Food>
    {
        public void Configure(EntityTypeBuilder<Food> builder)
        {
            builder.Property(x => x.Price).HasPrecision(7, 2);

            builder.Property(x => x.Title).IsRequired().HasMaxLength(256);

            builder.Property(x => x.Description).IsRequired().HasMaxLength(256);

            builder.Property(x => x.ImagePath).IsRequired();

            builder.HasOne(x => x.Category).WithMany(x => x.Burgers).HasForeignKey(x => x.CategoryId);

        }
    }
}

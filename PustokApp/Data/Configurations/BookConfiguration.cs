using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PustokApp.Models;

namespace PustokApp.Data.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(x => x.Id)
               .ValueGeneratedOnAdd()
               .HasDefaultValueSql("NEWID()");

            builder.HasMany(b => b.BookImages)
                .WithOne(b => b.Book)
                .HasForeignKey(b => b.BookId)
                .OnDelete(DeleteBehavior.Cascade); // esas data silindiyi zaman ona aid olan komekci datalarin da silinmesi

            builder.Property(x => x.Name).IsRequired().HasMaxLength(255);

            // Seed books using product images
            builder.HasData(
                new Book
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Name = "1984",
                    Description = "Dystopian social science fiction novel and cautionary tale.",
                    DiscountPercentage = 10,
                    Price = 19.99m,
                    AuthorId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    MainImageUrl = "assets/image/products/product-1.jpg",
                    HoverImageUrl = "assets/image/products/product-2.jpg",
                    IsNew = false,
                    IsFeatured = true,
                    InStock = true,
                    Code = 1001
                },
                new Book
                {
                    Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Name = "Pride and Prejudice",
                    Description = "A romantic novel of manners written by Jane Austen.",
                    DiscountPercentage = 0,
                    Price = 14.99m,
                    AuthorId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    MainImageUrl = "assets/image/products/product-3.jpg",
                    HoverImageUrl = "assets/image/products/product-4.jpg",
                    IsNew = false,
                    IsFeatured = false,
                    InStock = true,
                    Code = 1002
                },
                new Book
                {
                    Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    Name = "Adventures of Huckleberry Finn",
                    Description = "A novel by Mark Twain, first published in 1884.",
                    DiscountPercentage = 5,
                    Price = 12.50m,
                    AuthorId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    MainImageUrl = "assets/image/products/product-5.jpg",
                    HoverImageUrl = "assets/image/products/product-6.jpg",
                    IsNew = false,
                    IsFeatured = false,
                    InStock = true,
                    Code = 1003
                }
            );
        }
    }
}

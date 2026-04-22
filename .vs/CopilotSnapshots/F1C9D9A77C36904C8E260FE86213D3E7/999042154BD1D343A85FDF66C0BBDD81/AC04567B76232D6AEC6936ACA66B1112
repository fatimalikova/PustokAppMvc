using PustokApp.Attributes;
using PustokApp.Models.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustokApp.Models
{
    public class Book : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DiscountPercentage { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public Author Author { get; set; }
        public Guid AuthorId { get; set; }
        public string MainImageUrl { get; set; }
        public string HoverImageUrl { get; set; }
        public bool IsNew { get; set; }
        public bool IsFeatured { get; set; }
        public bool InStock { get; set; }
        public int Code { get; set; }
        public List<BookImage> BookImages { get; set; } 
        public List<BookTag> BookTags { get; set; }
        [NotMapped]
        public List<Guid> TagIds { get; set; }
        [NotMapped]
        [FileLength(2)]
        [FileTypes("image/jpeg", "image/jpg", "image/png", "image/webp")]
        public List<IFormFile> Files { get; set; }
        [NotMapped]
        [FileLength(2)]
        [FileTypes("image/jpeg", "image/jpg", "image/png", "image/webp")]
        public IFormFile MainImage { get; set; }
        [NotMapped]
        [FileLength(2)]
        [FileTypes("image/jpeg", "image/jpg", "image/png", "image/webp")]
        public IFormFile HoverImage { get; set; }
        public Book()
        {
            BookImages = [];
            BookTags = [];
        }
    }
}

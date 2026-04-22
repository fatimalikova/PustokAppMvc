using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using PustokApp.Attributes;
using PustokApp.Models.Common;

namespace PustokApp.Models
{
    public class Slider : BaseEntity
    {
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ButtonText { get; set; }
        public string ButtonUrl { get; set; }
        [NotMapped] // Bu property db-de saklanmaz, sadece dosya yükleme işlemi için kullanılır
        [FileLength(2)]
        [FileTypes("image/jpeg", "image/png", "image/gif")]
        public IFormFile File { get; set; }
    }
}

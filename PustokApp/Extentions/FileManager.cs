using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;

namespace PustokApp.Extentions
{
    public static class FileManager
    {
        public static string SaveFile(this IFormFile file, string folder)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));

            // Normalize folder: allow callers to pass "assets/image/products" or "wwwroot/assets/image/products" or "assets/image/products/"
            folder = (folder ?? string.Empty).Replace("\\", "/").Trim();
            if (folder.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
                folder = folder.Substring("wwwroot/".Length);
            if (folder.StartsWith("/"))
                folder = folder.Substring(1);

            // Avoid accidental duplicate segments like "assets/image/assets/image"
            folder = folder.Replace("assets/image/assets/image/", "assets/image/");

            // Build absolute directory under wwwroot
            var directory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folder ?? string.Empty);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var ext = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + ext;
            var path = Path.Combine(directory, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Return stored relative path (forward slashes) for saving in DB
            var relative = Path.Combine(folder ?? string.Empty, fileName).Replace("\\", "/");
            return relative;
        }

        public static bool IsImage(this IFormFile file)
        {
            if (file == null) return false;
            var contentType = file.ContentType ?? string.Empty;
            if (contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)) return true;
            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg" };
            return !string.IsNullOrEmpty(ext) && allowed.Contains(ext);
        }

        public static bool IsValidSize(this IFormFile file, int maxSizeInMB)
        {
            if (file == null) return true;
            return file.Length <= maxSizeInMB * 1024 * 1024;
        }
    }
}

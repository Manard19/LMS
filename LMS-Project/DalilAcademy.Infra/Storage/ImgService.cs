
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Storage;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DalilAcademy.Infra.Storage
{
    public class ImgService : IImageService
    {
        private readonly string _imgFolderPath = Path.Combine(
            Directory.GetCurrentDirectory(), "wwwroot", "images", "Courses");

        private static readonly string[] Allowed = { ".jpg", ".png", ".jpeg", ".webp" ,".jfif" };

        public async Task<string> SaveCourseImgAsync(Stream Content, string FileName, long Length)
        {
            if (Length == 0 || Length > 2 * 1024 * 1024)
                throw new InvalidException("Image must be less than 2 MB.");

            var ext = Path.GetExtension(FileName).ToLower();

            if (!Allowed.Contains(ext))
                throw new InvalidException("Only jpg, jpeg, png and webp are allowed.");

            Directory.CreateDirectory(_imgFolderPath);

            var name = $"{Guid.NewGuid()}{ext}";
            await using var file = File.Create(Path.Combine(_imgFolderPath, name));
            await Content.CopyToAsync(file);
            return "/images/Courses/" + name;
        }

        public void DeleteCourseImg(string ImgUrl)
        {
            if(string.IsNullOrEmpty(ImgUrl)) return;
            var path = Path.Combine(_imgFolderPath, Path.GetFileName(ImgUrl));
            if (File.Exists(path)) File.Delete(path);
        }
    }
}

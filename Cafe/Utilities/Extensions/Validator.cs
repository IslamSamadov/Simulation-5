using Cafe.Utilities.Enums;

namespace Cafe.Utilities.Extensions
{
    public static class Validator
    {
        public static bool ValidateFile(this IFormFile formFile, string type)
        {
            return formFile.ContentType.StartsWith(type);
        }

        public static bool ValidateSize(this IFormFile formFile, int size, FileSize fileSize)
        {
            long maxSize = fileSize switch
            {
                FileSize.KB => size * 1024L,
                FileSize.MB => size * 1024L * 1024L,
                FileSize.GB => size * 1024L * 1024L * 1024L,
                _ => 0
            };

            return formFile.Length <= maxSize;
        }


        public static async Task<string> CreateFile(this IFormFile formFile,params string[] roots)
        {
            string fileName = Guid.NewGuid().ToString() + "_" + formFile.FileName;
            string path = string.Empty;
            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }

            path = Path.Combine(path, fileName);
            using(FileStream fs = new FileStream(path, FileMode.Create))
            {
                await formFile.CopyToAsync(fs);

            }
            return fileName;
        }

        public static void DeleteFile(this string fileName, params string[] roots)
        {
            string path = string.Empty;
            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, fileName);
            File.Delete(path);
        }
    }
}

using System.Threading.Tasks;

namespace DewiMVC.FileHelpers
{
    public static class ExtensionMethods
    {
        public static bool CheckSize(this IFormFile file, int mb) { return file.Length > mb * 1024 * 1024; }

        public static bool CheckType(this IFormFile file, string path) { return file.ContentType.Contains(path); }


        public static async Task<string> FileUploadAsync(this IFormFile file, string folderPath) {
           string uniqueFileName = Guid.NewGuid().ToString() + file.FileName;

            string path = Path.Combine(folderPath,uniqueFileName);

            using FileStream stream = new FileStream(path,FileMode.Create);

            await file.CopyToAsync(stream);

            return uniqueFileName;
        }


        public static void DeletedFile(string path) {
            if (File.Exists(path)) {
                File.Delete(path);
            }
        
        
        }
    }
}

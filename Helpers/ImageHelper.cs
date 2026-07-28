using System.IO;
using System.Web;

namespace Web_Badminton.Helpers
{
    public static class ImageHelper
    {
        public static string SaveUploadedFile(HttpPostedFileBase file, string folder)
        {
            if (file == null || file.ContentLength == 0)
                return null;

            var uploadsPath = HttpContext.Current.Server.MapPath("~/Uploads/" + folder);
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var extension = Path.GetExtension(file.FileName);
            var fileName = Path.GetFileNameWithoutExtension(file.FileName);
            fileName = fileName.Replace(" ", "_");
            fileName = fileName + "_" + System.DateTime.Now.Ticks + extension;
            var filePath = Path.Combine(uploadsPath, fileName);

            file.SaveAs(filePath);

            return "/Uploads/" + folder + "/" + fileName;
        }

        public static bool DeleteFile(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl))
                return false;

            var filePath = HttpContext.Current.Server.MapPath("~" + fileUrl);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }

        public static bool DeleteUploadedFile(string fileUrl)
        {
            return DeleteFile(fileUrl);
        }

        public static string GetDefaultImage(string category = "product")
        {
            switch (category?.ToLower())
            {
                case "product":
                    return "/Content/images/default-product.png";
                case "avatar":
                    return "/Content/images/default-avatar.png";
                case "news":
                    return "/Content/images/default-news.png";
                case "guide":
                    return "/Content/images/default-guide.png";
                case "category":
                    return "/Content/images/default-category.png";
                case "brand":
                    return "/Content/images/default-brand.png";
                default:
                    return "/Content/images/default-product.png";
            }
        }
    }
}

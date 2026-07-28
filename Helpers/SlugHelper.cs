using System.Text.RegularExpressions;
using System.Text;

namespace Web_Badminton.Helpers
{
    public static class SlugHelper
    {
        public static string ToSlug(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            string slug = input.ToLowerInvariant();
            slug = Regex.Replace(slug, @"[àáạảãâầấậẩẫăằắặẳẵ]", "a");
            slug = Regex.Replace(slug, @"[èéẹẻẽêềếệểễ]", "e");
            slug = Regex.Replace(slug, @"[ìíịỉĩ]", "i");
            slug = Regex.Replace(slug, @"[òóọỏõôồốộổỗơờớợởỡ]", "o");
            slug = Regex.Replace(slug, @"[ùúụủũưừứựửữ]", "u");
            slug = Regex.Replace(slug, @"[ỳýỵỷỹ]", "y");
            slug = Regex.Replace(slug, @"đ", "d");
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"[\s-]+", "-");
            slug = slug.Trim('-');
            return slug;
        }
    }
}

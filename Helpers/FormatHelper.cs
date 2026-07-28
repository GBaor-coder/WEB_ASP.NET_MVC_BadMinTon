using System;
using System.Globalization;
using System.Text;

namespace Web_Badminton.Helpers
{
    public static class FormatHelper
    {
        public static string ToVND(this decimal amount)
        {
            return amount.ToString("N0", new CultureInfo("vi-VN")) + " \u20ab";
        }

        public static string ToVND(this decimal? amount)
        {
            if (!amount.HasValue)
                return "0 \u20ab";
            return amount.Value.ToVND();
        }

        public static string ToShortDate(DateTime date)
        {
            return date.ToString("dd/MM/yyyy");
        }

        public static string ToDateTime(DateTime date)
        {
            return date.ToString("dd/MM/yyyy HH:mm");
        }

        public static string TruncateText(this string input, int maxLength)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;
            if (input.Length <= maxLength)
                return input;
            return input.Substring(0, maxLength) + "...";
        }

        public static string GetStarRatingHtml(double rating)
        {
            var sb = new StringBuilder();
            sb.Append("<span class=\"star-rating\">");
            for (int i = 1; i <= 5; i++)
            {
                if (i <= Math.Floor(rating))
                    sb.Append("<i class=\"fas fa-star text-warning\"></i>");
                else if (i - rating < 1 && i - rating > 0)
                    sb.Append("<i class=\"fas fa-star-half-alt text-warning\"></i>");
                else
                    sb.Append("<i class=\"far fa-star text-warning\"></i>");
            }
            sb.Append("</span>");
            return sb.ToString();
        }

        public static string GetStatusBadgeHtml(string status)
        {
            string badgeClass, text;
            switch (status?.ToLower())
            {
                case "pending":
                    badgeClass = "bg-warning text-dark";
                    text = "Ch\u1edd x\u1eed l\u00fd";
                    break;
                case "confirmed":
                    badgeClass = "bg-info";
                    text = "\u0110\u00e3 x\u00e1c nh\u1eadn";
                    break;
                case "processing":
                    badgeClass = "bg-info";
                    text = "\u0110ang x\u1eed l\u00fd";
                    break;
                case "shipping":
                    badgeClass = "bg-primary";
                    text = "\u0110ang giao";
                    break;
                case "delivered":
                    badgeClass = "bg-success";
                    text = "\u0110\u00e3 giao";
                    break;
                case "cancelled":
                    badgeClass = "bg-danger";
                    text = "\u0110\u00e3 h\u1ee7y";
                    break;
                default:
                    badgeClass = "bg-secondary";
                    text = status;
                    break;
            }
            return string.Format("<span class=\"badge {0}\">{1}</span>", badgeClass, text);
        }

        public static string GenerateOrderCode(int orderId)
        {
            return "BD" + DateTime.Now.ToString("yyyyMMdd") + orderId.ToString("D4");
        }
    }
}

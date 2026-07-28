using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Web_Badminton.ViewModels;
using Web_Badminton.Helpers;

namespace Web_Badminton.Extensions
{
    public static class HtmlHelperExtensions
    {
        public static IHtmlString PaginationLinks(this HtmlHelper html, PaginationViewModel pagination, string actionName = "Index", string controllerName = "", object routeValues = null)
        {
            if (pagination == null || pagination.TotalPages <= 1)
                return MvcHtmlString.Empty;

            var sb = new StringBuilder();
            sb.Append("<nav aria-label=\"Page navigation\"><ul class=\"pagination justify-content-center\">");

            if (pagination.HasPreviousPage)
            {
                sb.AppendFormat("<li class=\"page-item\"><a class=\"page-link\" href=\"{0}\">&laquo; Tr&#432;&#7899;c</a></li>",
                    BuildPageUrl(html, pagination, pagination.PageNumber - 1, actionName, controllerName, routeValues));
            }
            else
            {
                sb.Append("<li class=\"page-item disabled\"><span class=\"page-link\">&laquo; Tr&#432;&#7899;c</span></li>");
            }

            foreach (var pageNum in pagination.PageNumbers)
            {
                if (pageNum == pagination.PageNumber)
                {
                    sb.AppendFormat("<li class=\"page-item active\"><span class=\"page-link\">{0}</span></li>", pageNum);
                }
                else
                {
                    sb.AppendFormat("<li class=\"page-item\"><a class=\"page-link\" href=\"{0}\">{1}</a></li>",
                        BuildPageUrl(html, pagination, pageNum, actionName, controllerName, routeValues), pageNum);
                }
            }

            if (pagination.HasNextPage)
            {
                sb.AppendFormat("<li class=\"page-item\"><a class=\"page-link\" href=\"{0}\">Sau &raquo;</a></li>",
                    BuildPageUrl(html, pagination, pagination.PageNumber + 1, actionName, controllerName, routeValues));
            }
            else
            {
                sb.Append("<li class=\"page-item disabled\"><span class=\"page-link\">Sau &raquo;</span></li>");
            }

            sb.Append("</ul></nav>");
            return new HtmlString(sb.ToString());
        }

        private static string BuildPageUrl(HtmlHelper html, PaginationViewModel pagination, int pageNumber, string actionName, string controllerName, object routeValues)
        {
            var routeDict = new System.Web.Routing.RouteValueDictionary();
            routeDict["page"] = pageNumber;

            if (!string.IsNullOrEmpty(pagination.SearchKeyword))
                routeDict["keyword"] = pagination.SearchKeyword;
            if (pagination.CategoryId.HasValue)
                routeDict["categoryId"] = pagination.CategoryId;
            if (pagination.BrandId.HasValue)
                routeDict["brandId"] = pagination.BrandId;
            if (!string.IsNullOrEmpty(pagination.SortBy))
                routeDict["sortBy"] = pagination.SortBy;

            if (routeValues != null)
            {
                var props = routeValues.GetType().GetProperties();
                foreach (var prop in props)
                {
                    var val = prop.GetValue(routeValues, null);
                    if (val != null)
                        routeDict[prop.Name] = val;
                }
            }

            var urlHelper = new UrlHelper(html.ViewContext.RequestContext);
            return urlHelper.Action(actionName, controllerName, routeDict);
        }

        public static IHtmlString ProductCard(this HtmlHelper html, ProductViewModel product)
        {
            var sb = new StringBuilder();
            string imageUrl = string.IsNullOrEmpty(product.ImageUrl) ? "/Content/images/default-product.png" : product.ImageUrl;
            string discountBadge = product.IsOnSale
                ? string.Format("<span class=\"badge bg-danger discount-badge\">-{0}%</span>", product.DiscountPercent)
                : "";
            string priceHtml = product.IsOnSale
                ? string.Format("<span class=\"product-price-old\">{0}</span><span class=\"product-price-new\">{1}</span>", product.Price.ToVND(), product.SalePrice.ToVND())
                : string.Format("<span class=\"product-price\">{0}</span>", product.Price.ToVND());

            sb.AppendFormat(@"
<div class=""col mb-4"">
    <div class=""card product-card h-100"">
        <a href=""/Product/Detail/{0}"" class=""product-card-link"">
            <div class=""product-card-img-wrapper"">
                <img src=""{1}"" class=""card-img-top product-card-img"" alt=""{2}"" loading=""lazy"">
                {3}
                <div class=""product-card-overlay"">
                    <button type=""button"" class=""btn btn-add-to-cart"" onclick=""addToCart({0})"" title=""Th&#234;m v&#224;o gi&#7887; h&#224;ng"">
                        <i class=""fas fa-shopping-cart""></i>
                    </button>
                    <a href=""/Product/Detail/{0}"" class=""btn btn-view-detail"" title=""Xem chi ti&#7871;t"">
                        <i class=""fas fa-eye""></i>
                    </a>
                </div>
            </div>
        </a>
        <div class=""card-body product-card-body"">
            <div class=""product-card-category"">{4}</div>
            <h6 class=""card-title product-card-title"">
                <a href=""/Product/Detail/{0}"">{5}</a>
            </h6>
            <div class=""product-card-rating"">
                {6}
                <span class=""review-count"">({7} &#273;&#225;nh gi&#225;)</span>
            </div>
            <div class=""product-card-price"">{8}</div>
        </div>
    </div>
</div>",
                product.ProductID,
                imageUrl,
                HttpUtility.HtmlAttributeEncode(product.ProductName),
                discountBadge,
                HttpUtility.HtmlEncode(product.CategoryName ?? ""),
                HttpUtility.HtmlEncode(product.ProductName),
                FormatHelper.GetStarRatingHtml(product.AverageRating),
                product.ReviewCount,
                priceHtml);

            return new HtmlString(sb.ToString());
        }

        public static IHtmlString StarRating(this HtmlHelper html, double rating, int maxStars = 5)
        {
            return new HtmlString(FormatHelper.GetStarRatingHtml(rating));
        }

        public static IHtmlString StarRatingInput(this HtmlHelper html, string name, int currentValue = 0)
        {
            var sb = new StringBuilder();
            sb.AppendFormat("<div class=\"star-rating-input\" id=\"{0}\">", name);
            for (int i = 1; i <= 5; i++)
            {
                string checkedAttr = i == currentValue ? "checked" : "";
                sb.AppendFormat("<input type=\"radio\" id=\"{0}_{1}\" name=\"{0}\" value=\"{1}\" {2}>", name, i, checkedAttr);
                sb.AppendFormat("<label for=\"{0}_{1}\"><i class=\"fas fa-star\"></i></label>", name, i);
            }
            sb.Append("</div>");
            return new HtmlString(sb.ToString());
        }

        public static IHtmlString Breadcrumb(this HtmlHelper html, List<BreadcrumbItem> items)
        {
            if (items == null || items.Count == 0)
                return MvcHtmlString.Empty;

            var sb = new StringBuilder();
            sb.Append("<nav aria-label=\"breadcrumb\"><ol class=\"breadcrumb\">");

            for (int i = 0; i < items.Count; i++)
            {
                if (i == items.Count - 1)
                {
                    sb.AppendFormat("<li class=\"breadcrumb-item active\" aria-current=\"page\">{0}</li>",
                        HttpUtility.HtmlEncode(items[i].Text));
                }
                else if (!string.IsNullOrEmpty(items[i].Url))
                {
                    sb.AppendFormat("<li class=\"breadcrumb-item\"><a href=\"{0}\">{1}</a></li>",
                        items[i].Url, HttpUtility.HtmlEncode(items[i].Text));
                }
                else
                {
                    sb.AppendFormat("<li class=\"breadcrumb-item\"><a href=\"/\">{0}</a></li>",
                        HttpUtility.HtmlEncode(items[i].Text));
                }
            }

            sb.Append("</ol></nav>");
            return new HtmlString(sb.ToString());
        }

        public static IHtmlString StatusBadge(this HtmlHelper html, string status)
        {
            return new HtmlString(FormatHelper.GetStatusBadgeHtml(status));
        }

        public static IHtmlString Truncate(this HtmlHelper html, string text, int maxLength)
        {
            return new HtmlString(HttpUtility.HtmlEncode(text.TruncateText(maxLength)));
        }

        public static IHtmlString ImageOrDefault(this HtmlHelper html, string imageUrl, string alt = "", string cssClass = "", string defaultCategory = "product")
        {
            string src = string.IsNullOrEmpty(imageUrl) ? ImageHelper.GetDefaultImage(defaultCategory) : imageUrl;
            return new HtmlString(string.Format("<img src=\"{0}\" alt=\"{1}\" class=\"{2}\" />",
                HttpUtility.HtmlAttributeEncode(src),
                HttpUtility.HtmlAttributeEncode(alt),
                HttpUtility.HtmlAttributeEncode(cssClass)));
        }

        public static IHtmlString CurrencyFormat(this HtmlHelper html, decimal amount)
        {
            return new HtmlString(amount.ToVND());
        }
    }

    public class BreadcrumbItem
    {
        public string Text { get; set; }
        public string Url { get; set; }
    }
}

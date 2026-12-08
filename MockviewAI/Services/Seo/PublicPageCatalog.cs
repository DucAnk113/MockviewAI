using MockviewAI.Models.Seo;

namespace MockviewAI.Services.Seo
{
    /// <summary>
    /// [SEO] Danh sách trang công khai: nguồn duy nhất cho sitemap.xml và header X-Robots-Tag.
    /// Thêm trang công khai mới thì khai báo ở đây và nhúng Partials/_SeoHead vào view.
    /// </summary>
    public static class PublicPageCatalog
    {
        #region Danh mục
        public static readonly IReadOnlyList<PublicPage> All = new List<PublicPage>
        {
            new("/", "weekly", 1.0),
            new("/Home/About", "monthly", 0.6),
            new("/Auth/Register", "monthly", 0.6),
            new("/Auth/Login", "monthly", 0.5),
            new("/Home/Privacy", "yearly", 0.3),
            new("/Home/Terms", "yearly", 0.3)
        };
        #endregion

        #region Tra cứu
        /// <summary>So khớp không phân biệt hoa thường và bỏ dấu / ở cuối ("/auth/login/" = "/Auth/Login").</summary>
        public static bool IsPublic(PathString path)
        {
            var value = path.HasValue ? path.Value!.TrimEnd('/') : string.Empty;
            if (value.Length == 0) value = "/";
            return All.Any(p => string.Equals(p.Path, value, StringComparison.OrdinalIgnoreCase));
        }
        #endregion
    }
}

using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MockviewAI.Models.Seo;
using MockviewAI.Services.Seo;

namespace MockviewAI.Controllers
{
    /// <summary>
    /// [SEO] robots.txt và sitemap.xml sinh từ PublicPageCatalog + Seo:BaseUrl,
    /// nên đổi tên miền chỉ cần sửa biến môi trường.
    /// </summary>
    [AllowAnonymous]
    public class SeoController : Controller
    {
        #region Fields
        private static readonly XNamespace SitemapNs = "http://www.sitemaps.org/schemas/sitemap/0.9";
        private readonly SeoOptions _seo;
        #endregion

        #region Constructor
        public SeoController(IOptions<SeoOptions> seo)
        {
            _seo = seo.Value;
        }
        #endregion

        #region Endpoints
        /// <summary>
        /// Cho phép thu thập toàn site: trang riêng tư đã tự chuyển về Đăng nhập và có header noindex.
        /// Chặn /Admin để bot không gõ cửa trang quản trị.
        /// </summary>
        [HttpGet("robots.txt")]
        [ResponseCache(Duration = 86400)]
        public ContentResult Robots()
        {
            var text = new StringBuilder()
                .AppendLine("User-agent: *")
                .AppendLine("Disallow: /Admin")
                .AppendLine()
                .Append("Sitemap: ").AppendLine(_seo.Absolute("/sitemap.xml"))
                .ToString();
            return Content(text, "text/plain", Encoding.UTF8);
        }

        [HttpGet("sitemap.xml")]
        [ResponseCache(Duration = 86400)]
        public ContentResult Sitemap()
        {
            var urls = PublicPageCatalog.All.Select(page => new XElement(SitemapNs + "url",
                new XElement(SitemapNs + "loc", _seo.Absolute(page.Path)),
                new XElement(SitemapNs + "changefreq", page.ChangeFrequency),
                new XElement(SitemapNs + "priority", page.Priority.ToString("0.0", CultureInfo.InvariantCulture))));

            var document = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(SitemapNs + "urlset", urls));
            return Content(document.Declaration + Environment.NewLine + document.Root, "application/xml", Encoding.UTF8);
        }
        #endregion
    }
}

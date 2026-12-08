namespace MockviewAI.Models.Seo
{
    /// <summary>[SEO] Một trang công khai được phép index và có mặt trong sitemap.xml.</summary>
    /// <param name="Path">Đường dẫn chuẩn (canonical), ví dụ "/Auth/Login".</param>
    /// <param name="ChangeFrequency">Giá trị changefreq của sitemap.</param>
    /// <param name="Priority">Giá trị priority của sitemap (0.0 - 1.0).</param>
    public sealed record PublicPage(string Path, string ChangeFrequency, double Priority);
}

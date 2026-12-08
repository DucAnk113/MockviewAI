namespace MockviewAI.Models.Seo
{
    /// <summary>
    /// [SEO] Cấu hình mục "Seo" (biến môi trường Seo__BaseUrl trên Dokploy).
    /// Không khai báo thì dùng tên miền chính thức, nên không bắt buộc thêm biến mới.
    /// </summary>
    public sealed class SeoOptions
    {
        public const string SectionName = "Seo";

        /// <summary>Địa chỉ gốc dùng cho canonical, sitemap và ảnh chia sẻ (không có dấu / ở cuối).</summary>
        public string BaseUrl { get; set; } = "https://mockviewai.com";

        public string SiteName { get; set; } = "MockviewAI";

        /// <summary>Ảnh chia sẻ link 1200x630 trong wwwroot.</summary>
        public string ShareImagePath { get; set; } = "/img/og-mockviewai.png";

        /// <summary>Ghép đường dẫn tương đối thành địa chỉ tuyệt đối.</summary>
        public string Absolute(string path) => BaseUrl.TrimEnd('/') + "/" + path.TrimStart('/');
    }
}

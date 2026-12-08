using MockviewAI.Models.Seo;

namespace MockviewAI.Models.ViewModels
{
    /// <summary>
    /// [SEO] Dữ liệu cho Partials/_SeoHead: tiêu đề, mô tả, canonical, thẻ chia sẻ và JSON-LD
    /// (trang hiện tại + ứng dụng MockviewAI kèm nhóm phát triển + câu hỏi thường gặp nếu có).
    /// Chỉ trang công khai (PublicPageCatalog) mới dùng; trang riêng tư được gắn noindex qua header.
    /// </summary>
    public sealed class SeoMetaViewModel
    {
        /// <summary>Nội dung thẻ title.</summary>
        public required string Title { get; init; }

        /// <summary>Mô tả 120 - 160 ký tự, hiện dưới tiêu đề trên Google.</summary>
        public required string Description { get; init; }

        /// <summary>Đường dẫn canonical, bỏ query (ví dụ ReturnUrl).</summary>
        public required string Path { get; init; }

        /// <summary>Kiểu trang schema.org: WebPage, AboutPage...</summary>
        public string PageType { get; init; } = "WebPage";

        /// <summary>Ngày cập nhật nội dung (dateModified); bỏ trống thì không ghi.</summary>
        public DateTime? DateModified { get; init; }

        /// <summary>Câu hỏi thường gặp để sinh JSON-LD FAQPage; rỗng thì bỏ qua.</summary>
        public IReadOnlyList<FaqItem> Faq { get; init; } = Array.Empty<FaqItem>();
    }
}

using MockviewAI.Models.Seo;
using MockviewAI.Services.InterviewQuestions;
using MockviewAI.Services.Interviews;

namespace MockviewAI.Services.Seo
{
    /// <summary>
    /// [SEO] Nội dung chữ của trang giới thiệu (Views/Home/Landing.cshtml).
    /// Số liệu đọc từ danh mục và hằng số thật để trang không nói sai khi hệ thống đổi.
    /// </summary>
    public static class LandingContent
    {
        #region Thẻ meta
        public const string Title = "MockviewAI - Luyện phỏng vấn IT bằng giọng nói với AI";

        public const string Description =
            "Luyện phỏng vấn IT bằng tiếng Việt: trả lời qua micro, AI nhận xét và hỏi sâu như buổi thật, chấm điểm từng câu cho 15 vị trí từ Backend, Tester đến BA.";
        #endregion

        #region Người phỏng vấn
        /// <summary>Câu hỏi mẫu theo khoá người phỏng vấn (InterviewerCatalog).</summary>
        public static readonly IReadOnlyDictionary<string, string> SampleQuestions = new Dictionary<string, string>
        {
            [InterviewerCatalog.HrKey] = "Vì sao bạn chọn ứng tuyển vị trí này ở thời điểm hiện tại?",
            [InterviewerCatalog.TechLeadKey] = "Chỉ mục trong cơ sở dữ liệu giúp truy vấn nhanh hơn như thế nào?",
            [InterviewerCatalog.ManagerKey] = "Hai việc gấp cùng đến hạn hôm nay, bạn xử lý ra sao?"
        };
        #endregion

        #region Câu hỏi thường gặp
        public static readonly IReadOnlyList<FaqItem> Faq = new List<FaqItem>
        {
            new("Có cần tải CV lên không?",
                "Không bắt buộc. Nếu tải CV dạng PDF, câu hỏi sẽ bám theo dự án và kinh nghiệm trong CV. File PDF chỉ dùng để phân tích, không được lưu lại."),
            new("Giọng nói của tôi có bị lưu không?",
                "Không. MockviewAI chỉ lưu văn bản câu trả lời và vài chỉ số giọng nói như âm lượng, tốc độ. File ghi âm không được lưu."),
            new("Không tiện nói thì có trả lời được không?",
                "Được. Ở chế độ Luyện tập bạn có thể gõ phím, xem lại và sửa văn bản trước khi gửi."),
            new("Điểm do AI chấm có chính xác không?",
                "Điểm và nhận xét chỉ để tham khảo khi luyện tập, không thay thế đánh giá của nhà tuyển dụng thật. Bạn xem được câu hỏi, câu trả lời và nhận xét của từng câu để tự kiểm tra."),
            new("MockviewAI có những vị trí nào?",
                $"{ItRoleCatalog.All.Count} vị trí IT: {JoinVietnamese(ItRoleCatalog.All.Select(r => r.Name))}. Câu hỏi chuyên môn đổi theo vị trí bạn chọn."),
            new("Mỗi buổi luyện có bao nhiêu câu?",
                $"Bạn chọn từ {InterviewService.MinQuestions} đến {InterviewService.MaxQuestions} câu hỏi chính. Người phỏng vấn có thể hỏi thêm khi câu trả lời còn thiếu ý.")
        };
        #endregion

        #region Helpers
        /// <summary>"A, B và C".</summary>
        private static string JoinVietnamese(IEnumerable<string> items)
        {
            var list = items.ToList();
            return list.Count < 2 ? string.Join("", list) : string.Join(", ", list.SkipLast(1)) + " và " + list[^1];
        }
        #endregion
    }
}

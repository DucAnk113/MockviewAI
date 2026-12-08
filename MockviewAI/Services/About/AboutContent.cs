using MockviewAI.Models.About;

namespace MockviewAI.Services.About
{
    /// <summary>
    /// [ABOUT] Nội dung trang Về chúng tôi: khảo sát đầu vào và góp ý bản thử nghiệm V1.
    /// Số liệu lấy từ slide bảo vệ và file khảo sát (Google Forms 7 - 12/10/2026), chỉ dùng số tổng hợp.
    /// </summary>
    public static class AboutContent
    {
        #region Thẻ meta
        public const string Title = "Về chúng tôi - MockviewAI";

        public const string Description =
            "MockviewAI là đồ án nghiên cứu của nhóm Ngũ Hổ Tướng, xây dựng từ khảo sát 54 người về nỗi lo khi phỏng vấn và góp ý của 21 người dùng thử bản V1.";

        /// <summary>Ngày cập nhật nội dung trang (JSON-LD dateModified).</summary>
        public static readonly DateTime LastUpdated = new(2026, 12, 8);
        #endregion

        #region Giới thiệu
        public const string TeamName = "Ngũ Hổ Tướng";
        public const string Course = "Unit 16 Computing Research Project (BTEC FPT Hà Nội)";
        public const string Supervisor = "Thầy Hà Ngọc Linh";
        public const string BetaDate = "28/10/2026";
        public const string BetaHost = "beta.mockviewai.com";
        #endregion

        #region Khảo sát
        public const string SurveyPeriod = "7 đến 12/10/2026";
        public const int ExpertInterviews = 5;

        /// <summary>Nhóm người trả lời: (tên nhóm, số người, hậu tố class màu).</summary>
        public static readonly IReadOnlyList<(string Label, int Count, string Modifier)> Respondents = new List<(string, int, string)>
        {
            ("sinh viên năm cuối", 29, "final-year"),
            ("mới tốt nghiệp", 11, "graduate"),
            ("đã đi làm 1–2 năm", 14, "working")
        };

        public static int RespondentTotal => Respondents.Sum(r => r.Count);

        public static readonly IReadOnlyList<SurveyFinding> Findings = new List<SurveyFinding>
        {
            new("Trả lời tự tin hơn khi được hỏi về dự án thật đã làm, so với khi được hỏi về bản thân.", 33, 54,
                "Câu hỏi bám theo CV của bạn",
                "Tải CV lên, người phỏng vấn sẽ hỏi sâu vào dự án và kinh nghiệm thật thay vì chỉ hỏi chung chung."),
            new("Sau buổi phỏng vấn, nhớ rõ những câu trả lời kém hơn những câu trả lời tốt.", 35, 54,
                "Xem lại từng câu",
                "Mỗi câu có nhãn, điểm và nhận xét riêng, để bạn thấy cả câu làm tốt chứ không chỉ câu làm hỏng."),
            new("Thường lo kiến thức của mình chưa đủ đáp ứng yêu cầu nhà tuyển dụng.", 26, 54,
                "Câu hỏi theo 15 vị trí IT",
                "Luyện đúng loại câu hỏi của vị trí mình nhắm tới, có người hỏi tiếp khi câu trả lời còn thiếu ý."),
            new("Khi người phỏng vấn im lặng, có xu hướng nói tiếp dù không còn gì để thêm.", 23, 54,
                "Chấm cả cách nói",
                "Điểm cách nói xét tốc độ, khoảng lặng và từ đệm, để bạn biết lúc nào nên dừng.")
        };

        /// <summary>Tỉ lệ sẵn sàng dùng ứng dụng luyện phỏng vấn với AI (mức 4 - 5): 30/53.</summary>
        public const int WouldUseAiPercent = 57;
        #endregion

        #region Bản thử nghiệm V1
        public const int BetaRespondents = 21;
        public const int BetaLessAnxious = 15;
        public const int BetaWantFollowUp = 13;

        public static readonly IReadOnlyList<BetaFeedbackRow> BetaFeedback = new List<BetaFeedbackRow>
        {
            new("AI không hỏi sâu khi câu trả lời còn mỏng", 14, "Nhận xét 1–2 câu và hỏi tiếp"),
            new("Ai cũng nhận cùng một bộ câu hỏi, không theo CV", 14, "Tải CV PDF, câu hỏi bám theo dự án và kinh nghiệm"),
            new("Chỉ nhận giọng nói trên Chrome / Edge và tiếng Việt", 12, "Giọng nói gửi tới Groq Whisper, hỗ trợ cả tiếng Anh"),
            new("Chấm điểm lỗi hoặc chậm", 11, "Xoay vòng nhiều khoá API, có cách chấm dự phòng"),
            new("Nghe nhầm thuật ngữ (C#, Docker)", 9, "Gemini sửa thuật ngữ sau khi chép giọng nói")
        };
        #endregion

        #region Công nghệ
        public static readonly IReadOnlyList<string> TechStack = new List<string>
        {
            "ASP.NET Core (.NET 10)", "MySQL 8", "Redis", "Google Gemini", "Groq Whisper", "Docker"
        };
        #endregion
    }
}

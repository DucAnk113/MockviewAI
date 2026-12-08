namespace MockviewAI.Models.About
{
    /// <summary>[ABOUT] Một vấn đề người dùng thử bản V1 gặp, số người đồng ý và cách bản hiện tại xử lý.</summary>
    public sealed record BetaFeedbackRow(string Problem, int Agree, string Solution);
}

namespace MockviewAI.Models.About
{
    /// <summary>
    /// [ABOUT] Một phát hiện từ khảo sát và tính năng MockviewAI làm để giải quyết nó.
    /// Agree = số người chọn mức 4 hoặc 5 trên thang 5 mức đồng ý.
    /// </summary>
    public sealed record SurveyFinding(string Statement, int Agree, int Total, string FeatureTitle, string FeatureText)
    {
        public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Agree / Total);
    }
}

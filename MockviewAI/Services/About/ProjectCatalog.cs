using MockviewAI.Models.About;

namespace MockviewAI.Services.About
{
    /// <summary>
    /// [ABOUT] Thông tin chung của dự án: nhóm phát triển, kho mã nguồn, email hỗ trợ.
    /// Nguồn duy nhất cho trang Về chúng tôi, Điều khoản, Quyền riêng tư và JSON-LD (Partials/_SeoHead).
    /// </summary>
    public static class ProjectCatalog
    {
        #region Liên hệ và mã nguồn
        public const string SupportEmail = "mockviewai@gmail.com";
        public const string RepoUrl = "https://github.com/LyraEverlyn/MockviewAI";
        public const string LicenseUrl = "https://opensource.org/licenses/MIT";
        #endregion

        #region Nhóm phát triển
        /// <summary>Người tạo dự án (creator trong JSON-LD, tác giả trong thẻ meta author).</summary>
        public const string CreatorHandle = "LyraEverlyn";

        public static readonly IReadOnlyList<TeamMember> Team = new List<TeamMember>
        {
            new("LoveKurumi1000", "LoveKurumi1000", "Trưởng nhóm", "https://github.com/LoveKurumi1000", "@LoveKurumi1000"),
            new("LyraEverlyn", "Lyra Everlyn", "Thành viên", "https://lyraeverlyn.github.io", "lyraeverlyn.github.io"),
            new("DucAnk113", "DucAnk113", "Thành viên", "https://github.com/DucAnk113", "@DucAnk113"),
            new("nguyenhaianh2006", "nguyenhaianh2006", "Thành viên", "https://github.com/nguyenhaianh2006", "@nguyenhaianh2006"),
            new("xhyzshiro", "Shiro", "Thành viên", "https://github.com/xhyzshiro", "@xhyzshiro")
        };

        public static TeamMember Creator => Team.First(m => m.Handle == CreatorHandle);

        public static bool IsLeader(TeamMember member) => member.Role == "Trưởng nhóm";
        #endregion
    }
}

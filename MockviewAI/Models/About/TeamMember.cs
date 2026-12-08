namespace MockviewAI.Models.About
{
    /// <summary>[ABOUT] Một thành viên nhóm phát triển (hiển thị bằng biệt danh / tài khoản GitHub).</summary>
    /// <param name="Handle">Tài khoản GitHub, dùng lấy ảnh đại diện github.com/{Handle}.png.</param>
    /// <param name="Name">Tên hiển thị.</param>
    /// <param name="Role">Vai trò trong nhóm.</param>
    /// <param name="Url">Trang cá nhân hoặc GitHub.</param>
    /// <param name="LinkLabel">Chữ hiển thị cho đường dẫn.</param>
    public sealed record TeamMember(string Handle, string Name, string Role, string Url, string LinkLabel)
    {
        public string AvatarUrl => $"https://github.com/{Handle}.png?size=128";
    }
}

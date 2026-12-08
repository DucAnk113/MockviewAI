using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MockviewAI.Models;
using MockviewAI.Models.DTOs;
using MockviewAI.Services.Feedbacks;
using MockviewAI.Services.SessionHistory;

namespace MockviewAI.Controllers
{
    /// <summary>
    /// [HOME] Trang giới thiệu, trang chủ, trang pháp lý, lịch sử luyện tập, xem lại hội thoại và góp ý.
    /// </summary>
    public class HomeController : Controller
    {
        #region Fields
        private const int RecentSessionCount = 2;

        private readonly ISessionHistoryService _history;
        private readonly IFeedbackService _feedback;
        #endregion

        #region Constructor
        public HomeController(ISessionHistoryService history, IFeedbackService feedback)
        {
            _history = history;
            _feedback = feedback;
        }
        #endregion

        private string CurrentEmail => User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

        #region Trang chủ và trang pháp lý
        /// <summary>
        /// [SEO] Địa chỉ gốc "/": khách thấy trang giới thiệu (để Google có nội dung để index),
        /// người đã đăng nhập thấy trang chủ như trước.
        /// </summary>
        [AllowAnonymous]
        [HttpGet]
        [Route("")]
        public Task<IActionResult> Root() =>
            User.Identity?.IsAuthenticated == true ? HomePageAsync() : Task.FromResult<IActionResult>(View("Landing"));

        /// <summary>Trang chủ: lời chào, thống kê nhanh và các buổi luyện gần nhất.</summary>
        [Authorize]
        [Route("Home")]
        [Route("Home/Index")]
        public Task<IActionResult> Index() => HomePageAsync();

        private async Task<IActionResult> HomePageAsync()
        {
            var recent = await _history.GetHistoryAsync(CurrentEmail, RecentSessionCount);
            return View(nameof(Index), recent);
        }

        /// <summary>[ABOUT] Trang Về chúng tôi: khảo sát đầu vào, bản thử nghiệm V1, nhóm phát triển.</summary>
        [AllowAnonymous]
        [HttpGet]
        public IActionResult About() => View();

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Terms()
        {
            return View();
        }
        #endregion

        #region Lịch sử và xem lại hội thoại
        [Authorize]
        [Route("Home/History")]
        public async Task<IActionResult> History()
        {
            var sessions = await _history.GetHistoryAsync(CurrentEmail);
            return View(sessions);
        }

        /// <summary>Xem lại từng câu hỏi, câu trả lời và xếp loại của một buổi; buổi của người khác coi như không tồn tại.</summary>
        [Authorize]
        [Route("Home/InterviewDetail/{id:int}")]
        public async Task<IActionResult> InterviewDetail(int id)
        {
            var detail = await _history.GetDetailAsync(CurrentEmail, id);
            if (detail == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy buổi luyện.";
                return RedirectToAction("History");
            }
            return View(detail);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Home/DeleteSession/{id:int}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            bool deleted = await _history.DeleteAsync(CurrentEmail, id);
            if (deleted) TempData["SuccessMessage"] = "Đã xoá buổi luyện.";
            else TempData["ErrorMessage"] = "Không tìm thấy buổi luyện.";
            return RedirectToAction("History");
        }
        #endregion

        #region Góp ý
        [Authorize]
        [HttpGet]
        [Route("Feedback")]
        [Route("Home/Feedback")]
        public IActionResult Feedback()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Feedback")]
        [Route("Home/Feedback")]
        public async Task<IActionResult> Feedback(FeedbackDto dto)
        {
            if (!ModelState.IsValid) return View();

            bool saved = await _feedback.SubmitAsync(CurrentEmail, dto);
            if (!saved) return RedirectToAction("Login", "Auth");
            return RedirectToAction("ThankYou");
        }

        [Authorize]
        public IActionResult ThankYou()
        {
            return View();
        }
        #endregion

    }
}

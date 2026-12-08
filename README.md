# MockviewAI 🤖👔

> Luyện phỏng vấn IT với AI trước khi bước vào buổi phỏng vấn thật.
> 🌐 **Bản chạy thật:** [mockviewai.com](https://mockviewai.com) · 📘 [English README](README.en.md)

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4)
![MySQL 8](https://img.shields.io/badge/MySQL-8.0-4479A1?logo=mysql&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-cache-DC382D?logo=redis&logoColor=white)
![Google Gemini](https://img.shields.io/badge/Google-Gemini-8E75B2?logo=googlegemini&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)
![License: MIT](https://img.shields.io/badge/License-MIT-green)

MockviewAI là nền tảng **luyện phỏng vấn kỹ thuật bằng AI** dành cho sinh viên IT năm cuối, người mới tốt nghiệp và người đi làm 1–2 năm. Người dùng trả lời bằng **giọng nói hoặc gõ chữ**. Sau mỗi câu trả lời, người phỏng vấn AI nhận xét ngắn và có thể hỏi tiếp, giống một buổi phỏng vấn thật. Kết thúc buổi luyện, người dùng nhận **bảng điểm chi tiết** và theo dõi được **mức độ lo âu** của mình qua từng buổi.

Đây là **đồ án tốt nghiệp** của nhóm **Ngũ Hổ Tướng** (Unit 16 Computing Research Project, BTEC FPT Hà Nội, giảng viên hướng dẫn: thầy Hà Ngọc Linh). Sản phẩm được xây dựng dựa trên:
- Khảo sát 54 người về nỗi lo khi đi phỏng vấn.
- Góp ý của 21 người dùng thử bản V1.

---

## 📌 Mục lục

- [Tính năng chính](#-tính-năng-chính)
- [Công nghệ sử dụng](#-công-nghệ-sử-dụng)
- [Kiến trúc](#-kiến-trúc)
- [Cấu trúc thư mục](#-cấu-trúc-thư-mục)
- [Chạy trên máy](#-chạy-trên-máy)
- [Triển khai thực tế](#️-triển-khai-thực-tế)
- [Nhóm phát triển](#-nhóm-phát-triển)
- [Đóng góp của tôi](#-đóng-góp-của-tôi-ducank113)
- [Các nhánh trong repo](#-các-nhánh-trong-repo)

---

## ✨ Tính năng chính

| Nhóm tính năng | Mô tả |
|---|---|
| **Phỏng vấn theo vị trí** | Chọn **15 vị trí IT** (Developer, Tester, BA, DevOps, Data…), chọn kiểu người phỏng vấn (HR, Tech Lead, Project Manager) và số câu hỏi lấy từ bộ đề có sẵn. |
| **Hai chế độ luyện** | **Luyện tập**: được trả lời lại, gõ thay vì nói, nghe lại câu hỏi. **Thi thật**: có thời gian suy nghĩ và giới hạn thời gian trả lời, không được làm lại; câu bỏ qua tính là sai. |
| **Trả lời bằng giọng nói** | Trình duyệt hiển thị chữ ngay khi đang nói. Bản ghi âm được **Groq Whisper** chép lại thành chữ và lọc lỗi "ảo giác". Sau đó **Gemini** gộp hai bản và sửa thuật ngữ IT (ví dụ "xi thăng" → C#). Bản ghi âm không được lưu lại. |
| **Người phỏng vấn biết hỏi tiếp** | Sau mỗi câu trả lời, AI nhận xét 1–2 câu và có thể hỏi sâu thêm, dựa trên ý chính của bộ đề và CV của ứng viên. Khi AI chậm hoặc lỗi, hệ thống dùng câu chuyển tiếp có sẵn. |
| **Câu hỏi theo CV** | Tải CV dạng PDF lên. Hệ thống tách chữ bằng PdfPig, Gemini đọc nội dung CV và **soạn câu hỏi bám theo dự án thật** của ứng viên, Groq kiểm duyệt lại. CV chỉ được lưu **trong trình duyệt** của người dùng. |
| **Chấm điểm bằng AI** | Gemini chấm nội dung, nêu điểm mạnh, điểm cần cải thiện và đánh giá từng câu (Đúng / Hướng khác / Hơi đặc biệt / Sai). Khi AI không phản hồi, hệ thống chấm dự phòng theo từ khoá. |
| **Cách nói và mức lo âu** | Đo âm lượng, khoảng lặng và độ biến thiên giọng ngay trên trình duyệt. Mỗi buổi có chỉ số lo âu, so sánh với buổi trước. |
| **Lịch sử luyện tập** | Xem lại các buổi đã luyện, đọc lại toàn bộ câu trả lời, nhận kết quả qua email (tuỳ chọn). |
| **Giao diện sáng / tối** | Ghi nhớ giao diện đã chọn, có nút đổi ở thanh điều hướng và trang Hồ sơ. |
| **Trang quản trị** | `/Admin` xem thống kê người dùng, buổi luyện, góp ý (chỉ xem, không sửa hay xoá). |
| **Đăng nhập an toàn** | Email + mật khẩu có xác thực OTP, đăng nhập Google OAuth 2.0, quên mật khẩu, khoá tạm khi nhập sai nhiều lần, Cloudflare Turnstile chống bot, giới hạn tần suất theo IP. |
| **SEO** | Trang giới thiệu, thẻ meta, ảnh chia sẻ, `robots.txt`, `sitemap.xml` và dữ liệu có cấu trúc (schema.org). |

---

## 🛠 Công nghệ sử dụng

| Tầng | Công nghệ |
|---|---|
| Framework | ASP.NET Core MVC trên **.NET 10** (C#) |
| Cơ sở dữ liệu | **MySQL 8.0** qua Entity Framework Core + Pomelo (tự chạy migration khi khởi động) |
| Bộ nhớ tạm | **Redis**: mã OTP, CV đang chờ xác nhận (30 phút), tóm tắt CV theo buổi (6 giờ) |
| AI | **Google Gemini** (chấm điểm, người phỏng vấn, sửa bản chép lời, đọc CV) · **Groq Whisper** (giọng nói → chữ) · xoay vòng nhiều khoá API cho cả hai |
| Xử lý CV | UglyToad.PdfPig (tách chữ từ PDF) |
| Lưu ảnh | Cloudinary (ảnh đại diện) |
| Email | SMTP (MailKit) |
| Bảo mật | Google OAuth 2.0, Cloudflare Turnstile, BCrypt, giới hạn tần suất IP, khoá đăng nhập, security headers |
| Cấu hình | DotNetEnv (`.env`) khi chạy trên máy · tab Environment của Dokploy khi chạy thật |
| Triển khai | Docker Compose trên VPS quản lý bằng **Dokploy** (Traefik + HTTPS tự động) |

---

## 🧩 Kiến trúc

```
Trình duyệt ──HTTPS──▶ Traefik (Dokploy) ──▶ web_mockview :8080 ──┬──▶ db_mockview    (MySQL 8.0)
                                                                 ├──▶ redis_mockview (Redis)
                                                                 ├──▶ Gemini API     (xoay vòng khoá)
                                                                 ├──▶ Groq API       (xoay vòng khoá)
                                                                 └──▶ Cloudinary · SMTP · Google OAuth · Turnstile
```

**Hành trình của một câu trả lời**

1. Trình duyệt ghi âm và hiện chữ ngay khi nói (Web Speech API).
2. `SpeechToTextService`: Groq Whisper → `WhisperHallucinationFilter` → `GeminiTranscriptNormalizer` (gộp với chữ của trình duyệt; nếu lỗi thì giữ bản gốc).
3. `InterviewService` lưu câu trả lời; `GeminiInterviewerTurnService` trả về lời nhận xét ngắn và câu hỏi tiếp (nếu có).
4. Hết buổi, `InterviewScoringService` chấm nội dung bằng Gemini (hoặc `BankKeywordScorer` khi không có AI), chấm cách nói và mức lo âu bằng code, rồi tạo trang kết quả và email.

**Xoay vòng khoá API**: `ApiKeyRotationHandler` gắn khoá vào mỗi request tới Gemini/Groq. Khi một khoá bị lỗi (401, 402, 403, 429), khoá đó tạm nghỉ 1 phút và request được gửi lại bằng khoá tiếp theo. Lỗi 5xx được thử lại một lần sau 1,5 giây.

---

## 📁 Cấu trúc thư mục

```
MockviewAI/
├── Controllers/            # Auth, Home, Interview, Cv, Profile, Onboarding, Admin, Seo
├── Data/
│   ├── ApplicationDbContext.cs
│   └── InterviewQuestions/ # Bộ đề: câu hỏi, ý chính, hướng trả lời, câu hỏi tiếp
├── Middleware/             # ErrorHandlingMiddleware (xử lý lỗi toàn cục)
├── Migrations/             # EF Core migrations
├── Models/                 # Entity, DTO, ViewModel
├── Repositories/           # Repository chung + người dùng
├── Services/
│   ├── Ai/                 # Chấm điểm, dựng prompt, Gemini client, phân tích cách nói & lo âu
│   ├── CvParser/           # Tách chữ PDF, Gemini đọc CV, lưu CV tạm (Redis)
│   ├── InterviewQuestions/ # Bộ đề, chọn câu hỏi, chấm dự phòng, lên kế hoạch hỏi tiếp
│   ├── Interviews/         # Luồng buổi phỏng vấn + người phỏng vấn AI
│   ├── KeyManagement/      # Xoay vòng khoá API (Gemini / Groq)
│   ├── Speech/             # Groq Whisper, lọc ảo giác, chuẩn hoá bản chép lời
│   ├── Security/           # Turnstile, khoá đăng nhập, chính sách mật khẩu, security headers
│   ├── Seo/  About/        # SEO, trang giới thiệu
│   └── ...                 # Auth, Emails, FileStorage, Profiles, Onboarding, Feedbacks, SessionHistory
├── Views/                  # Razor views + partial dùng chung
├── wwwroot/
│   ├── css/themes/         # Toàn bộ màu sắc nằm ở đây (sáng / tối)
│   ├── css/                # base.css, components.css, CSS riêng từng trang
│   └── js/                 # Script từng trang + hàm dùng chung
└── Program.cs              # Đăng ký DI + pipeline middleware
```

---

## 🚀 Chạy trên máy

**Cần có:** [.NET 10 SDK](https://dotnet.microsoft.com/download), [Docker Desktop](https://www.docker.com/products/docker-desktop), trình duyệt Chrome hoặc Edge (để hiện chữ khi nói).

**1. Bật MySQL và Redis bằng Docker**

Đổi tên `docker-compose.local.yml` thành `docker-compose.yml` trên máy (không commit đè bản production). Tạo file `.env` bên cạnh, có dòng `MYSQL_ROOT_PASSWORD=<mật khẩu tuỳ chọn>`, rồi chạy:

```bash
docker compose up -d
```

MySQL chạy ở `127.0.0.1:3306`, Redis ở `127.0.0.1:6379`.

**2. Tạo file `.env` cho ứng dụng**

Dự án đọc cấu hình bằng **DotNetEnv**. Tạo `.env` ở thư mục gốc solution. Hai dấu gạch dưới (`__`) tương ứng với một cấp cấu hình (`Section__Key` → `Section:Key`). Mẫu đầy đủ các biến (database, Redis, Gemini, Groq, SMTP, Google OAuth, Cloudinary, Turnstile…) có trong mục *Configure the application* của [README tiếng Anh](README.en.md#2-configure-the-application-env).

> ⚠️ Không bao giờ commit file `.env`. File này đã có trong `.gitignore`.

**3. Chạy ứng dụng**

```bash
dotnet run --project MockviewAI
```

Hoặc mở `MockviewAI.slnx` bằng Visual Studio, chọn profile **http** rồi bấm **F5**. Ứng dụng mở ở `http://localhost:9090`; migration của database tự chạy khi khởi động.

---

## ☁️ Triển khai thực tế

- Chạy bằng `docker-compose.yml` trên VPS quản lý bởi **Dokploy**, gồm 3 container trong cùng mạng nội bộ: `web_mockview`, `db_mockview`, `redis_mockview`. MySQL và Redis không mở ra ngoài Internet.
- **Traefik** (có sẵn trong Dokploy) trỏ `mockviewai.com` vào cổng 8080 của web và tự cấp chứng chỉ SSL.
- **Mọi thông tin bí mật** (hơn 30 biến: chuỗi kết nối, khoá API, SMTP, OAuth) nằm trong tab Environment của Dokploy, không nằm trong mã nguồn.
- Ứng dụng dùng tài khoản MySQL riêng (`mockview_user`), không dùng `root`.

---

## 👥 Nhóm phát triển

| Thành viên | Vai trò |
|---|---|
| [LoveKurumi1000](https://github.com/LoveKurumi1000) (Trần Minh Quang) | Trưởng nhóm |
| [Lyra Everlyn](https://github.com/LyraEverlyn) | Thành viên, người tạo dự án |
| [DucAnk113](https://github.com/DucAnk113) | Thành viên |
| [nguyenhaianh2006](https://github.com/nguyenhaianh2006) | Thành viên |
| [Shiro](https://github.com/xhyzshiro) | Thành viên |

Repo gốc của nhóm: [LyraEverlyn/MockviewAI](https://github.com/LyraEverlyn/MockviewAI). Repo này là bản lưu cá nhân của mình, giữ nguyên lịch sử commit của cả nhóm.

---

## 🙋 Đóng góp của tôi (DucAnk113)

- **Dựng giao diện ban đầu cho 7 trang của sản phẩm** (10/2026): Đăng ký, Trang chủ, Phòng phỏng vấn, Góp ý, Cảm ơn sau góp ý, Hồ sơ cá nhân và Lịch sử luyện tập.
- **Website landing page** (nhánh [`landing-page`](../../tree/landing-page), 11/2026):
  - **Hệ thống giao diện màu:** dùng design token (CSS custom properties), ghi nhớ lựa chọn của người dùng trên mọi trang. Ban đầu có 5 giao diện, sau đó nhóm rút gọn còn Sáng/Tối.
  - **Mô hình 3D trên Canvas ở phần đầu trang:** chuyển động theo tiến độ checklist và nhịp bài thở 4–6.
  - **Câu hỏi "Buổi phỏng vấn của bạn khi nào?":** làm nổi bật các việc cần làm trong checklist theo từng mốc thời gian.
  - **Trang nghiên cứu:** phần "Tóm tắt 1 phút" và "Nghĩa là gì với bạn".
- **Kết nối landing page với ứng dụng chính:**
  - Đăng nhập/đăng ký xong được đưa về đúng trang landing đang đọc (có danh sách địa chỉ được phép quay về).
  - Menu tài khoản trên landing.
  - Nội dung khác nhau cho khách và người đã đăng nhập.

---

## 🌿 Các nhánh trong repo

| Nhánh | Nội dung |
|---|---|
| `main` | Sản phẩm MockviewAI (ASP.NET Core), đúng bản đang chạy trên mockviewai.com |
| [`landing-page`](../../tree/landing-page) | Website landing page tĩnh (HTML/CSS/JS + Supabase) và trang nghiên cứu Unit 16 |

---

## 📄 Giấy phép

MIT. Xem file [LICENSE](LICENSE).

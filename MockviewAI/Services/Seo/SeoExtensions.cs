using MockviewAI.Models.Seo;

namespace MockviewAI.Services.Seo
{
    /// <summary>
    /// [SEO] Đăng ký cấu hình SEO và gắn noindex cho mọi trang HTML không nằm trong PublicPageCatalog.
    /// </summary>
    public static class SeoExtensions
    {
        #region Dịch vụ
        /// <summary>Dùng: builder.Services.AddSeo(builder.Configuration);</summary>
        public static IServiceCollection AddSeo(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<SeoOptions>(config.GetSection(SeoOptions.SectionName));
            return services;
        }
        #endregion

        #region Pipeline
        /// <summary>
        /// Trang riêng tư (Trang chủ sau đăng nhập, phỏng vấn, hồ sơ, OTP...) nhận "X-Robots-Tag: noindex, nofollow".
        /// Chỉ áp cho phản hồi HTML để không ảnh hưởng CSS, JS, ảnh. Dùng ngay sau UseAppSecurity.
        /// </summary>
        public static IApplicationBuilder UseSeoRobotsHeader(this IApplicationBuilder app)
        {
            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    var response = context.Response;
                    var isHtml = response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true;
                    if (isHtml && !PublicPageCatalog.IsPublic(context.Request.Path))
                        response.Headers["X-Robots-Tag"] = "noindex, nofollow";
                    return Task.CompletedTask;
                });

                await next();
            });

            return app;
        }
        #endregion
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PMS.Common
{
    /// <summary>
    /// Attribute kiểm tra quyền truy cập dựa trên Menu-Role
    /// Ngăn chặn user truy cập trực tiếp URL không có quyền
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class MenuAuthorizationAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Kiểm tra authentication: User đã đăng nhập chưa?
            var userId = context.HttpContext.Session.GetString(CommonConstants.UserId);
            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new RedirectToRouteResult(new
                    RouteValueDictionary(new { controller = "Login", action = "Index" }));
                return;
            }

            // Lấy tên controller đang được truy cập
            var controllerName = context.RouteData.Values["controller"]?.ToString();
            
            // Bỏ qua kiểm tra quyền cho các controller công khai
            var excludedControllers = new[] { "Home", "Login", "Guide", "UpdateAccount" };
            if (excludedControllers.Contains(controllerName, StringComparer.OrdinalIgnoreCase))
            {
                return;
            }

            // Lấy danh sách menu được phép từ Session (đã lưu khi login)
            var menusJson = context.HttpContext.Session.GetString(CommonConstants.Menus);
            if (string.IsNullOrEmpty(menusJson))
            {
                SetTempDataAlert(context, "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại!", "warning");
                context.Result = new RedirectToRouteResult(new
                    RouteValueDictionary(new { controller = "Login", action = "Index" }));
                return;
            }

            try
            {
                // Parse danh sách menu từ JSON
                var menus = JsonConvert.DeserializeObject<List<dynamic>>(menusJson);
                
                // Kiểm tra quyền: Controller hiện tại có trong danh sách menu được phép không?
                // Lưu ý: Menu.Url trong DB có dấu / ở đầu, cần TrimStart để so sánh
                var hasAccess = menus.Any(m => 
                {
                    var menuUrl = m.Url?.ToString()?.TrimStart('/');
                    return menuUrl?.Equals(controllerName, StringComparison.OrdinalIgnoreCase) == true;
                });

                if (!hasAccess)
                {
                    // Không có quyền: Chặn và redirect về trang chủ
                    SetTempDataAlert(context, 
                        "Bạn không có quyền truy cập chức năng này!", 
                        "error");
                    
                    context.Result = new RedirectToRouteResult(new
                        RouteValueDictionary(new { controller = "Home", action = "Index" }));
                    return;
                }
                
                // Có quyền: Cho phép tiếp tục vào controller
            }
            catch (Exception ex)
            {
                // Xử lý lỗi không mong muốn
                SetTempDataAlert(context, 
                    "Lỗi kiểm tra quyền truy cập: " + ex.Message, 
                    "error");
                
                context.Result = new RedirectToRouteResult(new
                    RouteValueDictionary(new { controller = "Home", action = "Index" }));
            }
        }

        /// <summary>
        /// Set thông báo alert để hiển thị cho user sau khi redirect
        /// </summary>
        private void SetTempDataAlert(AuthorizationFilterContext context, string message, string type)
        {
            var tempDataFactory = context.HttpContext.RequestServices
                .GetService(typeof(ITempDataDictionaryFactory)) as ITempDataDictionaryFactory;
                
            var tempData = tempDataFactory?.GetTempData(context.HttpContext);
            if (tempData != null)
            {
                tempData["AlertMessage"] = message;
                tempData["AlertType"] = type; // success, warning, error, info
            }
        }
    }
}


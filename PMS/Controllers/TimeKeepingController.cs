using Microsoft.AspNetCore.Mvc;
using PMS.Services;
using PMS.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;


namespace PMS.Controllers
{
    public class TimeKeepingController : Controller
    {
        private readonly ITimeKeepingService _timeKeepingService;

        public TimeKeepingController(ITimeKeepingService timeKeepingService)
        {
            _timeKeepingService = timeKeepingService;
        }


        public async Task<IActionResult> Index()
        {
            // Lấy danh sách các năm có dữ liệu chấm công
            var availableYears = await _timeKeepingService.GetAvailableYearsAsync();
            
            ViewBag.AvailableYears = availableYears ?? new List<int>();
            ViewBag.DefaultYear = availableYears?.FirstOrDefault() ?? DateTime.Now.Year; // Năm gần nhất
            
            return View();
        }

        public async Task<IActionResult> RenderLoaiCong(string loai, int nam, int quy = 0)
        {
            var request = new TimeKeepingRequest
            {
                Year = nam,
                Quarter = quy,
                Type = loai
            };

            try
            {
                // Truyền thông tin quý và năm cho View
                ViewBag.SelectedQuarter = quy;
                ViewBag.SelectedYear = nam;
                
                switch (loai)
                {
                    case "thoi_gian":
                        var timeKeepingData = await _timeKeepingService.GetAllEmployeesTimeKeepingAsync(request);
                        ViewBag.TimeKeepingData = timeKeepingData;
                        return PartialView("_TimeTable", timeKeepingData);
                        
                    case "ca_dem":
                        var nightShiftData = await _timeKeepingService.GetAllEmployeesNightShiftAsync(request);
                        ViewBag.NightShiftData = nightShiftData;
                        return PartialView("_NightTable", nightShiftData);
                        
                    case "them_gio":
                        var overtimeData = await _timeKeepingService.GetAllEmployeesOvertimeAsync(request);
                        ViewBag.OvertimeData = overtimeData;
                        return PartialView("_OverTimeTable", overtimeData);
                        
                    default:
                        var defaultData = await _timeKeepingService.GetAllEmployeesTimeKeepingAsync(request);
                        ViewBag.TimeKeepingData = defaultData;
                        return PartialView("_TimeTable", defaultData);
                }
            }
            catch (System.Exception)
            {
                // Trả về partial view mặc định nếu có lỗi
                return PartialView("_TimeTable");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTimeKeeping([FromBody] UpdateTimeKeepingRequest request)
        {
            try
            {
                var result = await _timeKeepingService.UpdateTimeKeepingAsync(request);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (System.Exception)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi cập nhật dữ liệu." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateNightShift([FromBody] UpdateNightShiftRequest request)
        {
            try
            {
                var result = await _timeKeepingService.UpdateNightShiftAsync(request);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (System.Exception)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi cập nhật dữ liệu ca đêm." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOvertime([FromBody] UpdateOvertimeRequest request)
        {
            try
            {
                var result = await _timeKeepingService.UpdateOvertimeAsync(request);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (System.Exception)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi cập nhật dữ liệu thêm giờ." });
            }
        }

        // Method test để kiểm tra dữ liệu
        public async Task<IActionResult> TestOvertimeData(int year = 2025, int quarter = 4)
        {
            try
            {
                var request = new TimeKeepingRequest
                {
                    Year = year,
                    Quarter = quarter,
                    Type = "them_gio"
                };

                var result = await _timeKeepingService.GetAllEmployeesOvertimeAsync(request);
                
                return Json(new { 
                    success = result.Success, 
                    message = result.Message,
                    totalEmployees = result.TotalEmployees,
                    departmentCount = result.DepartmentGroups?.Count ?? 0,
                    hasData = result.DepartmentGroups?.Any() == true,
                    departments = result.DepartmentGroups?.Select(d => new { 
                        name = d.DepartmentName, 
                        employeeCount = d.Employees?.Count ?? 0 
                    }).ToList()
                });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}", stackTrace = ex.StackTrace });
            }
        }

    }
}
//tesst
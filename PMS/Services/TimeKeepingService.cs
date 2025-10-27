using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PMS.Models;

namespace PMS.Services
{
    public class TimeKeepingService : ITimeKeepingService
    {
        private readonly PMSDbContext _context;

        public TimeKeepingService(PMSDbContext context)
        {
            _context = context;
        }

        public async Task<UpdateResponse> UpdateTimeKeepingAsync(UpdateTimeKeepingRequest request)
        {
            try
            {
                // Tìm hoặc tạo bản ghi TimeKeeping
                var timeKeeping = await _context.TblTimeKeepings
                    .FirstOrDefaultAsync(tk => tk.UserId == request.UserId
                                            && tk.Month == request.Month
                                            && tk.Year == request.Year
                                            && tk.Status == 1);

                if (timeKeeping == null)
                {
                    // Lấy giá trị mặc định từ TblTimeWork cho cột LV
                    var timeWork = await _context.TblTimeWorks
                        .FirstOrDefaultAsync(tw => tw.Year == request.Year && tw.Month == request.Month);

                    var defaultLV = timeWork?.WorkDay ?? 0;

                    // Tạo bản ghi mới
                    timeKeeping = new TblTimeKeeping
                    {
                        UserId = request.UserId,
                        Month = request.Month,
                        Year = request.Year,
                        Lv = defaultLV, // Đặt giá trị mặc định từ TblTimeWork
                        Status = 1,
                        CreatedDate = DateTime.Now,
                        CreatedUser = "System",
                        ModifiedDate = DateTime.Now,
                        ModifiedUser = "System"
                    };
                    _context.TblTimeKeepings.Add(timeKeeping);
                }

                // Cập nhật field tương ứng - xử lý null/empty value
                var normalizedValue = request.Value.HasValue && request.Value.Value != 0 ? request.Value : null;

                switch (request.FieldType.ToUpper())
                {
                    case "LV":
                        timeKeeping.Lv = normalizedValue;
                        break;
                    case "H":
                        timeKeeping.H = normalizedValue;
                        break;
                    case "P":
                        timeKeeping.P = normalizedValue;
                        break;
                    case "L":
                        timeKeeping.L = normalizedValue;
                        break;
                    case "OTS":
                        timeKeeping.Ots = normalizedValue;
                        break;
                    case "CD":
                        timeKeeping.Cd = normalizedValue;
                        break;
                    case "KL":
                        timeKeeping.Kl = normalizedValue;
                        break;
                    default:
                        return new UpdateResponse
                        {
                            Success = false,
                            Message = $"Field type '{request.FieldType}' không hợp lệ."
                        };
                }

                timeKeeping.ModifiedDate = DateTime.Now;
                timeKeeping.ModifiedUser = "System";

                await _context.SaveChangesAsync();

                return new UpdateResponse
                {
                    Success = true,
                    Message = "Cập nhật dữ liệu thành công."
                };
            }
            catch (Exception ex)
            {
                return new UpdateResponse
                {
                    Success = false,
                    Message = $"Lỗi khi cập nhật dữ liệu: {ex.Message}"
                };
            }
        }

        public async Task<UpdateResponse> UpdateNightShiftAsync(UpdateNightShiftRequest request)
        {
            try
            {
                // Tìm hoặc tạo bản ghi NightShift
                var nightShift = await _context.TblNightShifts
                    .FirstOrDefaultAsync(ns => ns.UserId == request.UserId
                                            && ns.Month == request.Month
                                            && ns.Year == request.Year
                                            && ns.Status == 1);

                // Xử lý null/empty value
                var normalizedValue = request.Value.HasValue && request.Value.Value != 0 ? request.Value : null;

                if (nightShift == null)
                {
                    // Tạo bản ghi mới
                    nightShift = new TblNightShift
                    {
                        UserId = request.UserId,
                        Month = request.Month,
                        Year = request.Year,
                        Value = normalizedValue,
                        Status = 1,
                        CreatedDate = DateTime.Now,
                        CreatedUser = "System",
                        ModifiedDate = DateTime.Now,
                        ModifiedUser = "System"
                    };
                    _context.TblNightShifts.Add(nightShift);
                }
                else
                {
                    nightShift.Value = normalizedValue;
                    nightShift.ModifiedDate = DateTime.Now;
                    nightShift.ModifiedUser = "System";
                }

                await _context.SaveChangesAsync();

                return new UpdateResponse
                {
                    Success = true,
                    Message = "Cập nhật dữ liệu ca đêm thành công."
                };
            }
            catch (Exception ex)
            {
                return new UpdateResponse
                {
                    Success = false,
                    Message = $"Lỗi khi cập nhật dữ liệu ca đêm: {ex.Message}"
                };
            }
        }

        public async Task<UpdateResponse> UpdateOvertimeAsync(UpdateOvertimeRequest request)
        {
            try
            {
                // Tìm hoặc tạo bản ghi Overtime
                var overtime = await _context.TblOvertimes
                    .FirstOrDefaultAsync(ot => ot.UserId == request.UserId
                                            && ot.Month == request.Month
                                            && ot.Year == request.Year
                                            && ot.Status == 1);

                // Xử lý null/empty value
                var normalizedValue = request.Value.HasValue && request.Value.Value != 0 ? request.Value : null;

                if (overtime == null)
                {
                    // Tạo bản ghi mới
                    overtime = new TblOvertime
                    {
                        UserId = request.UserId,
                        Month = request.Month,
                        Year = request.Year,
                        Status = 1,
                        CreatedDate = DateTime.Now,
                        CreatedUser = "System",
                        ModifiedDate = DateTime.Now,
                        ModifiedUser = "System"
                    };

                    // Cập nhật field tương ứng
                    switch (request.FieldType.ToUpper())
                    {
                        case "HOURS":
                            overtime.Hours = normalizedValue;
                            break;
                        case "VALUE":
                            overtime.Value = normalizedValue;
                            break;
                        default:
                            return new UpdateResponse
                            {
                                Success = false,
                                Message = $"Field type '{request.FieldType}' không hợp lệ. Chỉ chấp nhận 'Hours' hoặc 'Value'."
                            };
                    }

                    _context.TblOvertimes.Add(overtime);
                }
                else
                {
                    // Cập nhật field tương ứng
                    switch (request.FieldType.ToUpper())
                    {
                        case "HOURS":
                            overtime.Hours = normalizedValue;
                            break;
                        case "VALUE":
                            overtime.Value = normalizedValue;
                            break;
                        default:
                            return new UpdateResponse
                            {
                                Success = false,
                                Message = $"Field type '{request.FieldType}' không hợp lệ. Chỉ chấp nhận 'Hours' hoặc 'Value'."
                            };
                    }

                    overtime.ModifiedDate = DateTime.Now;
                    overtime.ModifiedUser = "System";
                }

                await _context.SaveChangesAsync();

                return new UpdateResponse
                {
                    Success = true,
                    Message = "Cập nhật dữ liệu thêm giờ thành công."
                };
            }
            catch (Exception ex)
            {
                return new UpdateResponse
                {
                    Success = false,
                    Message = $"Lỗi khi cập nhật dữ liệu thêm giờ: {ex.Message}"
                };
            }
        }

        // ===================================================================
        // CÁC PHƯƠNG THỨC MỚI ĐỂ HIỂN THỊ TẤT CẢ NHÂN VIÊN (KỂ CẢ CHƯA CÓ DỮ LIỆU)
        // ===================================================================

        public async Task<TimeKeepingResponse> GetAllEmployeesTimeKeepingAsync(TimeKeepingRequest request)
        {
            try
            {
                var response = new TimeKeepingResponse();

                // B1: Tính toán khoảng thời gian cần lọc
                DateTime periodStart, periodEnd;
                if (request.Quarter > 0)
                {
                    var startMonth = (request.Quarter - 1) * 3 + 1;
                    var endMonth = request.Quarter * 3;
                    periodStart = new DateTime(request.Year, startMonth, 1);
                    periodEnd = new DateTime(request.Year, endMonth, DateTime.DaysInMonth(request.Year, endMonth));
                }
                else
                {
                    periodStart = new DateTime(request.Year, 1, 1);
                    periodEnd = new DateTime(request.Year, 12, 31);
                }

                // B2: Lấy TẤT CẢ nhân viên có hiệu lực trong khoảng thời gian này
                var allEmployeesQuery = _context.TblUsers
                    .Join(_context.TblUserDepartments, u => u.Id, ud => ud.UserId, (u, ud) => new { u, ud })
                    .Join(_context.TblDepartments, x => x.ud.DepartmentId, d => d.Id, (x, d) => new { x.u, x.ud, d })
                    .Where(x => x.u.Status == 1
                             && x.d.Status == 1
                             // Lọc theo thời gian: UserDepartment phải có overlap với khoảng thời gian được chọn
                             && (x.ud.StartDate == null || x.ud.StartDate <= periodEnd)
                             && (x.ud.EndDate == null || x.ud.EndDate >= periodStart)
                             // Lọc UserDepartment: Lấy cả Status = 0 và Status = 1 nếu có overlap
                             && (x.ud.Status == 1 || x.ud.Status == 0))
                    .Select(x => new
                    {
                        UserId = x.u.Id,
                        FullName = x.u.Name,
                        UserCode = x.u.UserCode,
                        BankNo = x.u.BankNo,
                        DepartmentId = x.d.Id,
                        DepartmentName = x.d.Name,
                        ShortName = x.d.ShortName,
                        PositionName = "", // Không cần position cho chấm công
                        OrderNumber = x.ud.OrderNumber ?? 99, // Phòng chính có OrderNumber nhỏ hơn
                        StartDate = x.ud.StartDate, // Thêm để debug
                        EndDate = x.ud.EndDate // Thêm để debug
                    });

                var allEmployees = await allEmployeesQuery.ToListAsync();

                // Debug log - có thể bỏ sau khi test xong
                System.Diagnostics.Debug.WriteLine($"[DEBUG] TimeKeeping Period: {periodStart:yyyy-MM-dd} to {periodEnd:yyyy-MM-dd}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Found {allEmployees.Count} employees matching criteria:");
                foreach (var emp in allEmployees.Take(5)) // Chỉ log 5 người đầu
                {
                    System.Diagnostics.Debug.WriteLine($"  - {emp.FullName} ({emp.UserCode}) - Dept: {emp.DepartmentName} - Period: {emp.StartDate:yyyy-MM-dd} to {emp.EndDate?.ToString("yyyy-MM-dd") ?? "NULL"}");
                }

                // B3: Lấy dữ liệu chấm công đã có
                var timeKeepingQuery = _context.TblTimeKeepings
                    .Where(tk => tk.Year == request.Year && tk.Status == 1)
                    .Select(tk => new
                    {
                        tk.UserId,
                        tk.Month,
                        tk.Lv,
                        tk.H,
                        tk.P,
                        tk.L,
                        tk.Ots,
                        tk.Cd,
                        tk.Kl
                    });

                // Lọc theo quý nếu cần
                if (request.Quarter > 0)
                {
                    var startMonth = (request.Quarter - 1) * 3 + 1;
                    var endMonth = request.Quarter * 3;
                    timeKeepingQuery = timeKeepingQuery.Where(x => x.Month >= startMonth && x.Month <= endMonth);
                }

                var timeKeepingData = await timeKeepingQuery.ToListAsync();

                // B3.5: Lấy TblTimeWorks data cho tất cả các tháng trong request
                var months = GetMonthsToShow(request);
                var timeWorkData = await _context.TblTimeWorks
                    .Where(tw => tw.Year == request.Year && months.Contains(tw.Month))
                    .Select(tw => new { tw.Month, tw.WorkDay })
                    .ToListAsync();

                // B4: Gộp dữ liệu và tạo response
                var departmentGroups = allEmployees
                    .GroupBy(x => new { x.DepartmentId, x.DepartmentName, x.ShortName })
                    .Select(deptGroup => new DepartmentGroup
                    {
                        DepartmentId = deptGroup.Key.DepartmentId,
                        DepartmentName = deptGroup.Key.DepartmentName,
                        ShortName = deptGroup.Key.ShortName,
                        Employees = deptGroup
                            .GroupBy(x => new { x.UserId, x.FullName, x.UserCode })
                            .Select(empGroup => new TimeKeepingData
                            {
                                UserId = empGroup.Key.UserId,
                                FullName = empGroup.Key.FullName,
                                UserCode = empGroup.Key.UserCode,
                                BankNo = empGroup.Max(e => e.BankNo),
                                DepartmentName = deptGroup.Key.DepartmentName,
                                PositionName = "", // Không cần position cho chấm công
                                MonthlyData = CreateMonthlyTimeKeepingData(empGroup.Key.UserId, timeKeepingData.Cast<dynamic>().ToList(), request, timeWorkData.Cast<dynamic>().ToList())
                            })
                            .OrderBy(x => x.FullName)
                            .ToList()
                    })
                    .OrderBy(x => x.DepartmentName)
                    .ToList();

                // B4: Tính tổng năm cho mỗi nhân viên
                foreach (var dept in departmentGroups)
                {
                    foreach (var emp in dept.Employees)
                    {
                        emp.YearlyTotalLV = emp.MonthlyData.Values.Sum(x => x.LV);
                        emp.YearlyTotalH = emp.MonthlyData.Values.Sum(x => x.H);
                        emp.YearlyTotalP = emp.MonthlyData.Values.Sum(x => x.P);
                        emp.YearlyTotalL = emp.MonthlyData.Values.Sum(x => x.L);
                        emp.YearlyTotalOTS = emp.MonthlyData.Values.Sum(x => x.OTS);
                        emp.YearlyTotalCD = emp.MonthlyData.Values.Sum(x => x.CD);
                        emp.YearlyTotalKL = emp.MonthlyData.Values.Sum(x => x.KL);
                    }
                }

                response.DepartmentGroups = departmentGroups;
                response.TotalEmployees = departmentGroups.Sum(x => x.Employees.Count);
                response.Success = true;
                response.Message = "Lấy dữ liệu thành công (hiển thị tất cả nhân viên)";

                return response;
            }
            catch (Exception ex)
            {
                return new TimeKeepingResponse
                {
                    Success = false,
                    Message = $"Lỗi khi lấy dữ liệu: {ex.Message}"
                };
            }
        }

        public async Task<TimeKeepingResponse> GetAllEmployeesNightShiftAsync(TimeKeepingRequest request)
        {
            try
            {
                var response = new TimeKeepingResponse();

                // B1: Tính toán khoảng thời gian cần lọc
                DateTime periodStart, periodEnd;
                if (request.Quarter > 0)
                {
                    var startMonth = (request.Quarter - 1) * 3 + 1;
                    var endMonth = request.Quarter * 3;
                    periodStart = new DateTime(request.Year, startMonth, 1);
                    periodEnd = new DateTime(request.Year, endMonth, DateTime.DaysInMonth(request.Year, endMonth));
                }
                else
                {
                    periodStart = new DateTime(request.Year, 1, 1);
                    periodEnd = new DateTime(request.Year, 12, 31);
                }

                // B2: Lấy TẤT CẢ nhân viên có hiệu lực trong khoảng thời gian này
                var allEmployeesQuery = _context.TblUsers
                    .Join(_context.TblUserDepartments, u => u.Id, ud => ud.UserId, (u, ud) => new { u, ud })
                    .Join(_context.TblDepartments, x => x.ud.DepartmentId, d => d.Id, (x, d) => new { x.u, x.ud, d })
                    .Where(x => x.u.Status == 1
                             && x.d.Status == 1
                             // Lọc theo thời gian: UserDepartment phải có overlap với khoảng thời gian được chọn
                             && (x.ud.StartDate == null || x.ud.StartDate <= periodEnd)
                             && (x.ud.EndDate == null || x.ud.EndDate >= periodStart)
                             // Lọc UserDepartment: Lấy cả Status = 0 và Status = 1 nếu có overlap
                             && (x.ud.Status == 1 || x.ud.Status == 0))
                    .Select(x => new
                    {
                        UserId = x.u.Id,
                        FullName = x.u.Name,
                        UserCode = x.u.UserCode,
                        DepartmentId = x.d.Id,
                        DepartmentName = x.d.Name,
                        ShortName = x.d.ShortName
                    });

                var allEmployees = await allEmployeesQuery.ToListAsync();

                // B2: Lấy dữ liệu ca đêm đã có
                var nightShiftQuery = _context.TblNightShifts
                    .Where(ns => ns.Year == request.Year && ns.Status == 1)
                    .Select(ns => new
                    {
                        ns.UserId,
                        ns.Month,
                        ns.Value
                    });

                // Lọc theo quý nếu cần
                if (request.Quarter > 0)
                {
                    var startMonth = (request.Quarter - 1) * 3 + 1;
                    var endMonth = request.Quarter * 3;
                    nightShiftQuery = nightShiftQuery.Where(x => x.Month >= startMonth && x.Month <= endMonth);
                }

                var nightShiftData = await nightShiftQuery.ToListAsync();

                // B3: Gộp dữ liệu và tạo response
                var departmentGroups = allEmployees
                    .GroupBy(x => new { x.DepartmentId, x.DepartmentName, x.ShortName })
                    .Select(deptGroup => new DepartmentGroup
                    {
                        DepartmentId = deptGroup.Key.DepartmentId,
                        DepartmentName = deptGroup.Key.DepartmentName,
                        ShortName = deptGroup.Key.ShortName,
                        Employees = deptGroup
                            .GroupBy(x => new { x.UserId, x.FullName, x.UserCode })
                            .Select(empGroup => new TimeKeepingData
                            {
                                UserId = empGroup.Key.UserId,
                                FullName = empGroup.Key.FullName,
                                UserCode = empGroup.Key.UserCode,
                                DepartmentName = deptGroup.Key.DepartmentName,
                                MonthlyData = CreateMonthlyNightShiftData(empGroup.Key.UserId, nightShiftData.Cast<dynamic>().ToList(), request)
                            })
                            .OrderBy(x => x.FullName)
                            .ToList()
                    })
                    .OrderBy(x => x.DepartmentName)
                    .ToList();

                // B4: Tính tổng năm cho mỗi nhân viên
                foreach (var dept in departmentGroups)
                {
                    foreach (var emp in dept.Employees)
                    {
                        emp.YearlyTotalLV = emp.MonthlyData.Values.Sum(x => x.LV);
                    }
                }

                response.DepartmentGroups = departmentGroups;
                response.TotalEmployees = departmentGroups.Sum(x => x.Employees.Count);
                response.Success = true;
                response.Message = "Lấy dữ liệu ca đêm thành công (hiển thị tất cả nhân viên)";

                return response;
            }
            catch (Exception ex)
            {
                return new TimeKeepingResponse
                {
                    Success = false,
                    Message = $"Lỗi khi lấy dữ liệu ca đêm: {ex.Message}"
                };
            }
        }

        public async Task<TimeKeepingResponse> GetAllEmployeesOvertimeAsync(TimeKeepingRequest request)
        {
            try
            {
                var response = new TimeKeepingResponse();

                // B1: Tính toán khoảng thời gian cần lọc
                DateTime periodStart, periodEnd;
                if (request.Quarter > 0)
                {
                    var startMonth = (request.Quarter - 1) * 3 + 1;
                    var endMonth = request.Quarter * 3;
                    periodStart = new DateTime(request.Year, startMonth, 1);
                    periodEnd = new DateTime(request.Year, endMonth, DateTime.DaysInMonth(request.Year, endMonth));
                }
                else
                {
                    periodStart = new DateTime(request.Year, 1, 1);
                    periodEnd = new DateTime(request.Year, 12, 31);
                }

                // DEBUG: Log thông tin request
                System.Diagnostics.Debug.WriteLine($"[DEBUG OVERTIME] Request: Year={request.Year}, Quarter={request.Quarter}, Type={request.Type}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG OVERTIME] Period: {periodStart:yyyy-MM-dd} to {periodEnd:yyyy-MM-dd}");

                // B2: Lấy TẤT CẢ nhân viên có hiệu lực trong khoảng thời gian này
                var allEmployeesQuery = _context.TblUsers
                    .Join(_context.TblUserDepartments, u => u.Id, ud => ud.UserId, (u, ud) => new { u, ud })
                    .Join(_context.TblDepartments, x => x.ud.DepartmentId, d => d.Id, (x, d) => new { x.u, x.ud, d })
                    .Where(x => x.u.Status == 1
                             && x.d.Status == 1
                             // Lọc theo thời gian: UserDepartment phải có overlap với khoảng thời gian được chọn
                             && (x.ud.StartDate == null || x.ud.StartDate <= periodEnd)
                             && (x.ud.EndDate == null || x.ud.EndDate >= periodStart)
                             // Lọc UserDepartment: Lấy cả Status = 0 và Status = 1 nếu có overlap
                             && (x.ud.Status == 1 || x.ud.Status == 0))
                    .Select(x => new
                    {
                        UserId = x.u.Id,
                        FullName = x.u.Name,
                        UserCode = x.u.UserCode,
                        DepartmentId = x.d.Id,
                        DepartmentName = x.d.Name,
                        ShortName = x.d.ShortName
                    });

                var allEmployees = await allEmployeesQuery.ToListAsync();

                // DEBUG: Log số lượng nhân viên tìm được
                System.Diagnostics.Debug.WriteLine($"[DEBUG OVERTIME] Found {allEmployees.Count} employees matching criteria:");
                foreach (var emp in allEmployees.Take(5)) // Chỉ log 5 người đầu
                {
                    System.Diagnostics.Debug.WriteLine($"  - {emp.FullName} ({emp.UserCode}) - Dept: {emp.DepartmentName}");
                }

                // B2: Lấy dữ liệu thêm giờ đã có
                var overtimeQuery = _context.TblOvertimes
                    .Where(ot => ot.Year == request.Year && ot.Status == 1)
                    .Select(ot => new
                    {
                        ot.UserId,
                        ot.Month,
                        ot.Hours,
                        ot.Value
                    });

                // Lọc theo quý nếu cần
                if (request.Quarter > 0)
                {
                    var startMonth = (request.Quarter - 1) * 3 + 1;
                    var endMonth = request.Quarter * 3;
                    overtimeQuery = overtimeQuery.Where(x => x.Month >= startMonth && x.Month <= endMonth);
                }

                var overtimeData = await overtimeQuery.ToListAsync();

                // DEBUG: Log dữ liệu overtime
                System.Diagnostics.Debug.WriteLine($"[DEBUG OVERTIME] Found {overtimeData.Count} overtime records:");
                foreach (var ot in overtimeData.Take(5)) // Chỉ log 5 record đầu
                {
                    System.Diagnostics.Debug.WriteLine($"  - UserId: {ot.UserId}, Month: {ot.Month}, Hours: {ot.Hours}, Value: {ot.Value}");
                }

                // B3: Gộp dữ liệu và tạo response
                var departmentGroups = allEmployees
                    .GroupBy(x => new { x.DepartmentId, x.DepartmentName, x.ShortName })
                    .Select(deptGroup => new DepartmentGroup
                    {
                        DepartmentId = deptGroup.Key.DepartmentId,
                        DepartmentName = deptGroup.Key.DepartmentName,
                        ShortName = deptGroup.Key.ShortName,
                        Employees = deptGroup
                            .GroupBy(x => new { x.UserId, x.FullName, x.UserCode })
                            .Select(empGroup => new TimeKeepingData
                            {
                                UserId = empGroup.Key.UserId,
                                FullName = empGroup.Key.FullName,
                                UserCode = empGroup.Key.UserCode,
                                DepartmentName = deptGroup.Key.DepartmentName,
                                MonthlyData = CreateMonthlyOvertimeData(empGroup.Key.UserId, overtimeData.Cast<dynamic>().ToList(), request)
                            })
                            .OrderBy(x => x.FullName)
                            .ToList()
                    })
                    .OrderBy(x => x.DepartmentName)
                    .ToList();

                // B4: Tính tổng năm cho mỗi nhân viên
                foreach (var dept in departmentGroups)
                {
                    foreach (var emp in dept.Employees)
                    {
                        emp.YearlyTotalLV = emp.MonthlyData.Values.Sum(x => x.LV);
                    }
                }

                response.DepartmentGroups = departmentGroups;
                response.TotalEmployees = departmentGroups.Sum(x => x.Employees.Count);
                response.Success = true;
                response.Message = "Lấy dữ liệu thêm giờ thành công (hiển thị tất cả nhân viên)";

                return response;
            }
            catch (Exception ex)
            {
                return new TimeKeepingResponse
                {
                    Success = false,
                    Message = $"Lỗi khi lấy dữ liệu thêm giờ: {ex.Message}"
                };
            }
        }

        // ===================================================================
        // CÁC HELPER METHODS
        // ===================================================================

        private Dictionary<int, MonthData> CreateMonthlyTimeKeepingData(int userId, List<dynamic> timeKeepingData, TimeKeepingRequest request, List<dynamic> timeWorkData)
        {
            var result = new Dictionary<int, MonthData>();

            // Tạo các tháng trống dựa trên request
            var months = GetMonthsToShow(request);
            foreach (var month in months)
            {
                result[month] = new MonthData { Month = month };
            }

            // Tạo HashSet để track những tháng đã có record trong DB
            var monthsWithData = new HashSet<int>();

            // Điền dữ liệu có sẵn từ TimeKeeping
            // Group by userId và month để tránh duplicate, lấy record đầu tiên (nếu có nhiều)
            var userMonthData = timeKeepingData
                .Where(d => d.UserId == userId)
                .GroupBy(d => d.Month)
                .Select(g => g.First()) // Lấy record đầu tiên nếu có duplicate
                .ToList();

            foreach (var data in userMonthData)
            {
                if (result.ContainsKey(data.Month))
                {
                    monthsWithData.Add(data.Month); // Đánh dấu tháng này đã có data

                    result[data.Month] = new MonthData
                    {
                        Month = data.Month,
                        LV = data.Lv ?? 0,
                        H = data.H ?? 0,
                        P = data.P ?? 0,
                        L = data.L ?? 0,
                        OTS = data.Ots ?? 0,
                        CD = data.Cd ?? 0,
                        KL = data.Kl ?? 0
                    };
                }
            }

            // Điền giá trị mặc định cho LV từ TblTimeWork CHỈ cho những tháng CHƯA có record trong DB
            foreach (var month in months)
            {
                if (result.ContainsKey(month) && !monthsWithData.Contains(month))
                {
                    var timeWork = timeWorkData.FirstOrDefault(tw => tw.Month == month);
                    if (timeWork != null)
                    {
                        // Chỉ điền giá trị mặc định cho tháng CHƯA có record trong DB
                        result[month].LV = timeWork.WorkDay;
                    }
                }
            }

            return result;
        }

        private Dictionary<int, MonthData> CreateMonthlyNightShiftData(int userId, List<dynamic> nightShiftData, TimeKeepingRequest request)
        {
            var result = new Dictionary<int, MonthData>();

            // Tạo các tháng trống dựa trên request
            var months = GetMonthsToShow(request);
            foreach (var month in months)
            {
                result[month] = new MonthData { Month = month };
            }

            // Điền dữ liệu có sẵn - Group để tránh duplicate
            var userMonthData = nightShiftData
                .Where(d => d.UserId == userId)
                .GroupBy(d => d.Month)
                .Select(g => g.First())
                .ToList();

            foreach (var data in userMonthData)
            {
                if (result.ContainsKey(data.Month))
                {
                    result[data.Month] = new MonthData
                    {
                        Month = data.Month,
                        LV = data.Value ?? 0 // Dùng LV để hiển thị số ca đêm
                    };
                }
            }

            return result;
        }

        private Dictionary<int, MonthData> CreateMonthlyOvertimeData(int userId, List<dynamic> overtimeData, TimeKeepingRequest request)
        {
            var result = new Dictionary<int, MonthData>();

            // Tạo các tháng trống dựa trên request
            var months = GetMonthsToShow(request);
            foreach (var month in months)
            {
                result[month] = new MonthData { Month = month };
            }

            // Điền dữ liệu có sẵn - Group để tránh duplicate
            var userMonthData = overtimeData
                .Where(d => d.UserId == userId)
                .GroupBy(d => d.Month)
                .Select(g => g.First())
                .ToList();

            foreach (var data in userMonthData)
            {
                if (result.ContainsKey(data.Month))
                {
                    result[data.Month] = new MonthData
                    {
                        Month = data.Month,
                        LV = data.Hours ?? 0,  // LV hiển thị số giờ (Hours)
                        H = data.Value ?? 0    // H hiển thị số công (Value)
                    };
                }
            }

            return result;
        }

        private List<int> GetMonthsToShow(TimeKeepingRequest request)
        {
            if (request.Quarter > 0)
            {
                var startMonth = (request.Quarter - 1) * 3 + 1;
                var endMonth = request.Quarter * 3;
                return Enumerable.Range(startMonth, 3).ToList();
            }
            else
            {
                return Enumerable.Range(1, 12).ToList(); // Tất cả 12 tháng
            }
        }

        // Helper method để debug - kiểm tra logic lọc thời gian
        private bool IsUserDepartmentValidForPeriod(DateTime? startDate, DateTime? endDate, DateTime periodStart, DateTime periodEnd)
        {
            // Logic lọc: UserDepartment có hiệu lực nếu:
            // 1. StartDate <= periodEnd (bắt đầu trước hoặc trong kỳ)
            // 2. EndDate >= periodStart (kết thúc sau hoặc trong kỳ) hoặc EndDate = null (chưa kết thúc)

            var startValid = startDate == null || startDate.Value.Date <= periodEnd.Date;
            var endValid = endDate == null || endDate.Value.Date >= periodStart.Date;

            System.Diagnostics.Debug.WriteLine($"[DEBUG] Period check: Start={startDate?.ToString("yyyy-MM-dd") ?? "NULL"} End={endDate?.ToString("yyyy-MM-dd") ?? "NULL"} vs Query={periodStart:yyyy-MM-dd} to {periodEnd:yyyy-MM-dd}");
            System.Diagnostics.Debug.WriteLine($"[DEBUG] StartValid={startValid} (Start <= PeriodEnd), EndValid={endValid} (End >= PeriodStart) => Result={startValid && endValid}");

            return startValid && endValid;
        }

        // Public method để test logic lọc từ controller (có thể xóa sau)
        public async Task<string> TestUserDepartmentFiltering(int year, int quarter = 0)
        {
            DateTime periodStart, periodEnd;
            if (quarter > 0)
            {
                var startMonth = (quarter - 1) * 3 + 1;
                var endMonth = quarter * 3;
                periodStart = new DateTime(year, startMonth, 1);
                periodEnd = new DateTime(year, endMonth, DateTime.DaysInMonth(year, endMonth));
            }
            else
            {
                periodStart = new DateTime(year, 1, 1);
                periodEnd = new DateTime(year, 12, 31);
            }

            var userDepartments = await _context.TblUserDepartments
                .Where(ud => ud.UserId == 1) // Lấy TẤT CẢ bản ghi của User ID 1, kể cả Status = 0
                .Select(ud => new { ud.UserId, ud.DepartmentId, ud.StartDate, ud.EndDate, ud.Status })
                .ToListAsync();

            var result = $"Test filtering for Year {year}, Quarter {quarter} (Period: {periodStart:yyyy-MM-dd} to {periodEnd:yyyy-MM-dd})\n";
            result += $"User ID 1 has {userDepartments.Count} UserDepartment records:\n";

            // Test thủ công với case cụ thể
            var testStart = new DateTime(2024, 1, 1);
            var testEnd = new DateTime(2024, 6, 30);
            var q1Start = new DateTime(2024, 1, 1);
            var q1End = new DateTime(2024, 3, 31);
            var manualTest = IsUserDepartmentValidForPeriod(testStart, testEnd, q1Start, q1End);
            result += $"Manual test: 2024-01-01 to 2024-06-30 vs Q1 2024-01-01 to 2024-03-31 => {manualTest}\n";

            foreach (var ud in userDepartments)
            {
                var isTimeValid = IsUserDepartmentValidForPeriod(ud.StartDate, ud.EndDate, periodStart, periodEnd);
                var statusText = ud.Status == 1 ? "ACTIVE" : "INACTIVE";
                var finalValid = isTimeValid; // Bỏ điều kiện Status để test
                result += $"  - Dept {ud.DepartmentId}: {ud.StartDate?.ToString("yyyy-MM-dd") ?? "NULL"} to {ud.EndDate?.ToString("yyyy-MM-dd") ?? "NULL"} | Status: {statusText} | TimeValid: {isTimeValid} => {(finalValid ? "VALID" : "INVALID")}\n";
            }

            return result;
        }

        public async Task<List<int>> GetAvailableYearsAsync()
        {
            try
            {
                // Lấy tất cả UserDepartment có StartDate và EndDate
                var userDepartments = await _context.TblUserDepartments
                    .Where(ud => ud.StartDate != null) // Chỉ lấy những record có StartDate
                    .Select(ud => new { ud.StartDate, ud.EndDate })
                    .ToListAsync();

                var allYears = new HashSet<int>();

                // Duyệt qua từng UserDepartment để tạo danh sách năm
                foreach (var ud in userDepartments)
                {
                    if (ud.StartDate.HasValue)
                    {
                        var startYear = ud.StartDate.Value.Year;
                        var endYear = ud.EndDate?.Year ?? DateTime.Now.Year; // Nếu EndDate = null thì lấy đến năm hiện tại

                        // Thêm tất cả các năm từ StartDate đến EndDate
                        for (int year = startYear; year <= endYear; year++)
                        {
                            allYears.Add(year);
                        }
                    }
                }

                // Nếu không có dữ liệu nào, thêm năm hiện tại
                if (!allYears.Any())
                {
                    allYears.Add(DateTime.Now.Year);
                }

                // Chuyển thành List và sắp xếp từ gần nhất đến xa nhất
                return allYears.OrderByDescending(x => x).ToList();
            }
            catch (Exception)
            {
                // Nếu có lỗi, trả về năm hiện tại
                return new List<int> { DateTime.Now.Year };
            }
        }
    }
}
using System.Collections.Generic;
using System.Threading.Tasks;
using PMS.Models;

namespace PMS.Services
{
    public interface ITimeKeepingService
    {
        /// <summary>
        /// Lấy dữ liệu chấm công theo thời gian cho TẤT CẢ nhân viên (kể cả chưa có dữ liệu)
        /// </summary>
        Task<TimeKeepingResponse> GetAllEmployeesTimeKeepingAsync(TimeKeepingRequest request);

        /// <summary>
        /// Lấy dữ liệu ca đêm cho TẤT CẢ nhân viên (kể cả chưa có dữ liệu)
        /// </summary>
        Task<TimeKeepingResponse> GetAllEmployeesNightShiftAsync(TimeKeepingRequest request);

        /// <summary>
        /// Lấy dữ liệu thêm giờ cho TẤT CẢ nhân viên (kể cả chưa có dữ liệu)
        /// </summary>
        Task<TimeKeepingResponse> GetAllEmployeesOvertimeAsync(TimeKeepingRequest request);

        /// <summary>
        /// Cập nhật dữ liệu chấm công theo thời gian
        /// </summary>
        Task<UpdateResponse> UpdateTimeKeepingAsync(UpdateTimeKeepingRequest request);

        /// <summary>
        /// Cập nhật dữ liệu ca đêm
        /// </summary>
        Task<UpdateResponse> UpdateNightShiftAsync(UpdateNightShiftRequest request);

        /// <summary>
        /// Cập nhật dữ liệu thêm giờ
        /// </summary>
        Task<UpdateResponse> UpdateOvertimeAsync(UpdateOvertimeRequest request);

        /// <summary>
        /// Lấy danh sách các năm có dữ liệu chấm công (sắp xếp từ gần nhất đến xa nhất)
        /// </summary>
        Task<List<int>> GetAvailableYearsAsync();
    }
}

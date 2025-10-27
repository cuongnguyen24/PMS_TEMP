using System;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

#nullable disable

namespace PMS.Models
{
    public partial class TblDepartment
    {
        public TblDepartment()
        {
            TblUserDepartments = new HashSet<TblUserDepartment>();
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "Chưa nhập tên phòng ban!")]
        [MaxLength(150, ErrorMessage = "Tên không được vượt quá 150 ký tự")]
        public string Name { get; set; }
        [MaxLength(50, ErrorMessage = "Tên viết tắt không được quá 50 ký tự")]
        [Required(ErrorMessage = "Chưa nhập tên viết tắt!")]
        public string ShortName { get; set; }
        [MaxLength(300, ErrorMessage = "Mô tả không được vượt quá 300 ký tự")]
        public string Description { get; set; }

        [MaxLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        public string Note { get; set; }

        public int Status { get; set; }
        public int? OrderNumber { get; set; }

        public virtual ICollection<TblUserDepartment> TblUserDepartments { get; set; }
    }
}

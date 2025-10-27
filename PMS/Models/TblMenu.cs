using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace PMS.Models
{
    public partial class TblMenu
    {
        public TblMenu()
        {
            TblMenuRoles = new HashSet<TblMenuRole>();
        }

        public int Id { get; set; }
        public int ParentId { get; set; }
        public int TypeMenu { get; set; }

        [Required(ErrorMessage = "Chưa nhập đường dẫn chức năng")]
        public string Url { get; set; }

        [Required(ErrorMessage ="Chưa nhập tên chức năng")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Chưa nhập thứ tự chức năng")]
        public int OrderNumber { get; set; }
        public string IconUrl { get; set; }
        public string MetaTitle { get; set; }
        public int Status { get; set; }

        public virtual ICollection<TblMenuRole> TblMenuRoles { get; set; }
    }
}

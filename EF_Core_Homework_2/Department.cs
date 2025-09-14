using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Homework_2
{
    public partial class Department
    {
        public int DepartmentId { get; set; }

        public decimal? DepartmentFinancing { get; set; } = null!;

        public string? DepartmentName { get; set; } = null!;
        
    }

}

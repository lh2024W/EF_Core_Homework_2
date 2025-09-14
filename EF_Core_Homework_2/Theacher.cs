using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Homework_2
{
    public partial class Teacher
    {
        public int TeacherId { get; set; }
        public DateOnly? TeacherEmploymentDate { get; set; } = null!;

        public string TeacherName { get; set; } = null!;
        public decimal? TeacherPremium { get; set; } = null!;
        public decimal? TeacherSalary { get; set; } = null!;

        public string TeacherSurname { get; set; } = null!;

    }
}

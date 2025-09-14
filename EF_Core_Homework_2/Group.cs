using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Homework_2
{
    public partial class Group
    {
        public int GroupId { get; set; }

        public string? GroupName { get; set; } = null!;
        public int? GroupRating { get; set; } = null!;

        public int? GroupYear { get; set; } = null!;

     
    }
}

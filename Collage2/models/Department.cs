using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Collage2.models
{
    public class Department
    {
        [Key]
        public int Department_id { get; set; }

        [Required]
        public string D_name { get; set; }

        // 1 Department handles M Courses
        public virtual ICollection<Course> Courses { get; set; }

        // 1 Department conducts M Exams
        public virtual ICollection<Exams> Exams { get; set; }
    }
}

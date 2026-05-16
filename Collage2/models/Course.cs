using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Collage2.models
{
    public class Course
    {
        [Key]
        public int Course_id {  get; set; }

        [Required]
        public string Course_name { get; set; }

        [Required]
        public string Duration { get;   set; }

        // FK → DEPARTMENT (handles: 1 Department handles M Courses)
        [ForeignKey("DEPARTMENT")]
        public int Department_id { get; set; }
        public Department DEPARTMENT { get; set; }

        // M:M → STUDENT (enrols)
        public virtual ICollection<Student_Course> Student_Course { get; set; }
    }
}

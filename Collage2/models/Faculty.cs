using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Collage2.models
{
    public class Faculty
    {
        [Key]
        public int F_id { get; set; }

        [Required]
        public string Name {get; set; }


        [Required]  
        public string Department { get; set; }

        [Required]
        public double salary { get; set; }

        [Required]
        public string Mobile_no { get; set; }


        // Relationships

        // 1 Faculty teaches M Students
        public virtual ICollection<Student> Students { get; set; }

        // M:M → SUBJECTS (takes)
        public virtual ICollection<Faculty_Subjects> Faculty_Subjects { get; set; }







    }
}

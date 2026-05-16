using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Collage2.models
{
    public class Student
    {
        [Key]
        public int S_id {  get; set; }

        [Required]
        public string F_Name { get; set; }

        [Required]
        public string L_Name { get; set; }

        [Required]
        public string Name { get; set; }


        [Required]
        public string Address { get; set; }

        [Required]
        public string Phone_no { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        public int Age { get; set; }

        // Relationships

        // FK → HOSTEL (living: 1 Hostel has M Students)
        [ForeignKey("Hostel")]
        public int Hostel_id { get; set; }
        public Hostel hostel { get; set; }

        // M:M → COURSE (enrols)
        public virtual ICollection<Student_Course> Student_Course { get; set; }


        // FK → FACULTY (teaches: 1 Faculty teaches M Students)
        [ForeignKey("Faculty")]
        public int F_id { get; set; }
        public Faculty Faculty { get; set; }

        // M:1 → EXAMS (belongs)
        [ForeignKey("Exams")]
        public int Exam_code { get; set; }
        public Exams Exams { get; set; }





    }
}

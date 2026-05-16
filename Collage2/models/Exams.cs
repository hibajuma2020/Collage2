using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Collage2.models
{
    public class Exams
    {
        [Key]
        public  int Exam_code{ get; set; }

        [Required]
        public string Room{ get; set; }

        [Required]
        public DateTime Date{ get; set; }

        [Required]
        public TimeOnly  Time { get; set; }

        // FK → DEPARTMENT (conducts: 1 Department conducts M Exams)
        [ForeignKey("DEPARTMENT")]
        public int Department_id { get; set; }
        public Department Department { get; set; }

        // 1 Exam belongs to M Students
        public virtual ICollection<Student> Students { get; set; }


    }
}

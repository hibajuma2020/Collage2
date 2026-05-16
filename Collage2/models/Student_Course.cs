using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Collage2.models
{
    public class Student_Course
    {
        [ForeignKey("Student")]
        public int S_id { get; set; }
        public Student Student { get; set; }

        [ForeignKey("Course")]
        public int Course_id { get; set; }
        public Course Course { get; set; }
    
}
}

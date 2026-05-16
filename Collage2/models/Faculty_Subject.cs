using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Collage2.models
{
    public class Faculty_Subjects
    {

        [ForeignKey("Faculty")]
        public int F_id { get; set; }
        public Faculty Faculty { get; set; }

        [ForeignKey("Subjects")]
        public int Subject_id { get; set; }
        public Subjects Subjects { get; set; }
    }
}

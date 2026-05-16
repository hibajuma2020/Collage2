using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Collage2.models
{
    public class Subjects
    {
        [Key]
        public int Subject_id { get; set; }

        [Required]
        public string Subject_name { get; set; }

        // M:M → FACULTY (takes)
        public virtual ICollection<Faculty_Subjects> Faculty_Subjects { get; set;}
        
        }
}

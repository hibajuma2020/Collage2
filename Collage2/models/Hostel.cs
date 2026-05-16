using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Collage2.models
{
    public class Hostel
    {
        [Key]
        public int  Hostel_id {  get; set; }

        [Required]
        public string Hostel_name {  get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Pin_code { get; set; }

        [Required]
        public string No_of_seats { get; set; }

        // 1 Hostel has M Students (living)
        public virtual ICollection<Student> Students { get; set; }
    

}
}

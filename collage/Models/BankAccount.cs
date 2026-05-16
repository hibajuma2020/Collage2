using System;
using System.Collections.Generic;
using System.Text;

namespace collage.Models
{
    public class BankAccount
    {
         int Id { get; set; }
         string OwingAccountName { get; set; }
        double Balance { get; set; } = 0;

    }
}

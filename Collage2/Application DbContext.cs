using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Collage2
{
    public class Application_DbContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            //connection to database
            options.UseSqlServer(" Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=Collage2; Integrated Security=true; TrustServerCertificate=True ");

        }
    }
}
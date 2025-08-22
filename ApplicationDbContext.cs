//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Data.Entity;
//using System.ComponentModel.DataAnnotations.Schema;
//namespace CreativeAgency.Web.Models
//{
//    public class ApplicationDbContext : DbContext
//    {
//        // This constructor tells EF to use the connection string named "DefaultConnection"
//        // from the Web.config file.
//        public ApplicationDbContext() : base("DefaultConnection")
//        {
//        }

//        // This DbSet property tells Entity Framework to create a table called "Contacts"
//        // based on the ContactFormModel class.
//        public DbSet<ContactFormModel> Contacts { get; set; }

//    }
//}

using System.Data.Entity;

namespace CreativeAgency.Web.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<ContactFormModel> Contacts { get; set; }
    }
}
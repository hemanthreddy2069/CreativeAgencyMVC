using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace CreativeAgency.Web.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }  // PK

        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; }

        [Required, StringLength(30)]
        public string Enquiry { get; set; }   // store enum as text

        [Required, StringLength(2000)]
        public string Summary { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
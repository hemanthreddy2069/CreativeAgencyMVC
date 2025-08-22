using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CreativeAgency.Web.Models
{
    public class ContactFormModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enquiry Type is required")]
        [Display(Name = "Enquiry Type")]
        public string EnquiryType { get; set; }

        [Required(ErrorMessage = "Summary is required")]
        [DataType(DataType.MultilineText)]
        public string Summary { get; set; }

        public DateTime SubmissionDate { get; set; }
    }
}
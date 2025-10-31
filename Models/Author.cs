using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sebastian_Ioana_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Email Address")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? Email { get; set; }

        public ICollection<Book>? Books { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}

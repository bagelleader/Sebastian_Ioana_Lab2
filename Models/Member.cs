using System.ComponentModel.DataAnnotations;

namespace Sebastian_Ioana_Lab2.Models
{
    public class Member
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Prenumele este obligatoriu.")]
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage =
            "Prenumele trebuie să înceapă cu majusculă (ex: Ana, Ana Maria, Ana-Maria).")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Prenumele trebuie să aibă între 3 și 30 de caractere.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Numele de familie este obligatoriu.")]
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage =
            "Numele trebuie să înceapă cu majusculă (ex: Popescu, Deac).")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Numele trebuie să aibă între 3 și 30 de caractere.")]
        public string? LastName { get; set; }

        [StringLength(70, ErrorMessage = "Adresa nu poate depăși 70 de caractere.")]
        public string? Adress { get; set; }

        [EmailAddress(ErrorMessage = "Introduceți o adresă de email validă.")]
        public string Email { get; set; }

        // SARCINA 3: prima cifră trebuie să fie 0 -> doar formatul 07xxxxxxxx (10 cifre)
        [RegularExpression(@"^07\d{8}$", ErrorMessage =
            "Numărul de telefon trebuie să înceapă cu 0 și să conțină 10 cifre (ex: 07xxxxxxxx).")]
        public string? Phone { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum RequestTypes
{
    [Display(Name = "Loan Request")]

    Loan = 1,

    [Display(Name = "Credit Card Request")]

    CreditCard = 2,


    [Display(Name = "Debit Card Request")]
    DebitCard = 3,

    [Display(Name = "Account Opening")]
    AccountOpening = 4,
}

public enum Categories
{
    [Display(Name = "Individual Customer")]
    Individual = 1,

    [Display(Name = "Corporate Customer")]
    Corporate = 2,
}

namespace Models
{

    public class BankCustomer
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [StringLength(8)]
        public required string AccountNumber { get; set; }

        public required string Name { get; set; }

        public required RequestTypes RequestType { get; set; }


        [StringLength(14)]
        public required string NationalId { get; set; }


        public required Categories CustomerCategory { get; set; }


    }
}

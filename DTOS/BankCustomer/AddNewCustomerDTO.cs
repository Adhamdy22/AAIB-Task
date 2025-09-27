using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOS.BankCustomer
{
    public class AddNewCustomerDTO
    {

        [Required(ErrorMessage = "AccountNumber is required.")]
        [StringLength(8, ErrorMessage = "AccountNumber cannot exceed 8 digits.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "AccountNumber must be exactly 8 digits.")]
        public required string AccountNumber { get; set; }


        [Required(ErrorMessage = "CustomerName is required.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "CustomerName must contain letters only.")]
        public required string CustomerName { get; set; }

        [Required(ErrorMessage = "NationalId is required.")]
        [StringLength(14, ErrorMessage = "NationalId cannot exceed 14 digits.")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "NationalId must be exactly 14 digits.")]
        public required string NationalId { get; set; }


        [Required(ErrorMessage = "RequestType is required.")]
        public required int RequestType { get; set; }


        [Required(ErrorMessage = "Category is required.")]
        public required int Category { get; set; }


    }
}

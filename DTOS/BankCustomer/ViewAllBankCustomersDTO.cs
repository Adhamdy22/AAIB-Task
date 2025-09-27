using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOS.BankCustomer
{
    public class ViewAllBankCustomersDTO
    {
        public required string CustomerName { get; set; }

        public required string AccountNumber { get; set; }

        public required string RequestType { get; set; }

        public required string NationalId { get; set; }

        public required string CustomerCategory { get; set; }

    }
}

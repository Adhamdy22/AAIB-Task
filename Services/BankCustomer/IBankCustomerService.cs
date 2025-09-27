using DTOS.BankCustomer;
using System;
using Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.BankCustomer
{
    public interface IBankCustomerService
    {
        public Task<List<ViewAllBankCustomersDTO>> GetAllCustomers();

        public Task<AddNewCustomerResponse> AddNewCustomer(AddNewCustomerDTO newCustomerDTO);
    }
}

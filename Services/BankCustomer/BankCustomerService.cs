using DTOS.BankCustomer;
using Services.Extensions;
using Microsoft.AspNetCore.Identity;
using Models;
using Repos.repos.Classes;
using Repos.repos.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Services.BankCustomer
{
    public class BankCustomerService : IBankCustomerService
    {
        private readonly IBankCustomerRepo _bankCustomerRepo;

        public BankCustomerService(IBankCustomerRepo bankCustomerRepo)
        {
            _bankCustomerRepo = bankCustomerRepo;

        }

        public async Task<AddNewCustomerResponse> AddNewCustomer(AddNewCustomerDTO newCustomerDTO)
        {
            if (newCustomerDTO == null)
            {
                return new AddNewCustomerResponse
                {
                    Success = false,
                    ErrorMessage = "Data Is Required"
                };
            }

            var nationalidexists = await _bankCustomerRepo.AnyAsync(x=>x.NationalId == newCustomerDTO.NationalId);

            if (nationalidexists)
            {
                return new AddNewCustomerResponse
                {
                    Success = false,
                    ErrorMessage = "National Id Exists , so The Added Customer exists in the Bank"
                };
            }

            var accountnumberexists = await _bankCustomerRepo.AnyAsync(x => x.AccountNumber == newCustomerDTO.AccountNumber);

            if (accountnumberexists)
            {
                return new AddNewCustomerResponse
                {
                    Success = false,
                    ErrorMessage = "Account Number Exists , so Give The Added Customer Another Account Number"
                };
            }

            var customer = new Models.BankCustomer
            {
                Name = newCustomerDTO.CustomerName,
                NationalId = newCustomerDTO.NationalId,
                AccountNumber = newCustomerDTO.AccountNumber,
                CustomerCategory = (Categories)newCustomerDTO.Category,
                RequestType = (RequestTypes)newCustomerDTO.RequestType

            };

            await _bankCustomerRepo.AddAsync(customer);
            await _bankCustomerRepo.SaveChangesAsync();

            return new AddNewCustomerResponse
            {
                Success = true,
                ErrorMessage = "Customer Added Successfully"
            };


        }

        public async Task<List<ViewAllBankCustomersDTO>> GetAllCustomers()
        {
            var customers = await _bankCustomerRepo.GetAll()
            .AsNoTracking()
            .Select(x => new ViewAllBankCustomersDTO
            {
                CustomerName = x.Name,
                AccountNumber = x.AccountNumber,
                NationalId = x.NationalId,
                RequestType = x.RequestType.GetDisplayName(),
                CustomerCategory = x.CustomerCategory.GetDisplayName(),
           })
           .ToListAsync();

           return customers;
        }
    }
}

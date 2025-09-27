using DTOS.Auth.Login;
using DTOS.BankCustomer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Auth;
using Services.BankCustomer;

namespace Presentation.Controllers
{

    [Authorize(Roles ="Admin")]
    public class CustomerController : Controller
    {

        private readonly IBankCustomerService _bankCustomerService;

        public CustomerController(IBankCustomerService bankCustomerService)
        {

            _bankCustomerService = bankCustomerService;
        }
        public async Task<IActionResult> CustomersList()
        {
            var customers = await _bankCustomerService.GetAllCustomers();

            if (customers == null || customers.Count == 0)
            {
                ViewBag.ErrorMessage = "No Customers Exist";
                return View(new List<ViewAllBankCustomersDTO>());
            }

            return View(customers);
        }
        [HttpGet]
        public IActionResult AddCustomer()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer(AddNewCustomerDTO newCustomerDTO)
        {
            if (!ModelState.IsValid)
                return View(newCustomerDTO);

            var result = await _bankCustomerService.AddNewCustomer(newCustomerDTO);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.ErrorMessage ?? "Customer creation failed";
                return View(newCustomerDTO);
            }

            //TempData["SuccessMessage"] = "Customer added successfully!";
            return RedirectToAction("CustomersList");
        }
    }
}

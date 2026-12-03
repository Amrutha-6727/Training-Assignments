using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;

namespace PO.Mvc.Web.UI.Controllers;

public class CustomersController : Controller
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }
    public async Task<IActionResult>Index()
    {
        ViewData["PageTitle"] = "Bajaj customer list!";
        var customer = await _customerService.GetAllCustomersAsync();
        if (customer.Count > 0)
        {
            return View(customer);
        }
        else
        {
            ViewData["ErrorMessage"] = "Customers Data not found!";
            return View();
        }
    }

}

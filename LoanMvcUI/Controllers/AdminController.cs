using LoanMvcUI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace LoanMvcUI.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;

        public AdminController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5182/");
        }

    
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

    
        [HttpPost]
        public async Task<IActionResult> Login(AdminLoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _httpClient.PostAsJsonAsync(
                "api/Admin/login",
                model
            );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Dashboard");
            }

            ModelState.AddModelError("", "Invalid username or password");
            return View(model);
        }

        public async Task<IActionResult> Dashboard()
        {
            var dashboard = await _httpClient.GetFromJsonAsync<DashboardModel>(
                "api/Admin/dashboard"
            );

            return View(dashboard);
    }
    
       [HttpPost]
        public async Task<IActionResult> FilterByLoanType(string loanType)
        {
            var loans = await _httpClient.GetFromJsonAsync<List<AdminLoanModel>>(
                $"api/Admin/loans/by-type?loanType={loanType}"
            );

            ViewBag.Loans = loans;

            var dashboard = await _httpClient.GetFromJsonAsync<DashboardModel>(
                "api/Admin/dashboard"
            );

            return View("Dashboard", dashboard);
        }

        [HttpPost]
        public async Task<IActionResult> SearchByAadhar(string aadharNumber)
        {
            var loans = await _httpClient.GetFromJsonAsync<List<AdminLoanModel>>(
                $"api/Admin/loans/by-aadhar?aadharNumber={aadharNumber}"
            );

            ViewBag.Loans = loans;

            var dashboard = await _httpClient.GetFromJsonAsync<DashboardModel>(
                "api/Admin/dashboard"
            );

            return View("Dashboard", dashboard);
        }
    }
    }
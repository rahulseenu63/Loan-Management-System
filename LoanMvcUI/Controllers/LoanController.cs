using LoanMvcUI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace LoanMvcUI.Controllers
{
    public class LoanController : Controller
    {
        private readonly HttpClient _httpClient;

        public LoanController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5182/");
        }

        [HttpGet]
        public IActionResult ApplyLoan(string loanType)
        {
            var model = new LoanModel();

            if (!string.IsNullOrEmpty(loanType))
            {
                model.LoanType = loanType;
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ApplyLoan(LoanModel model)
        {
   
            if (model.LoanType == "Personal")
            {
                if (model.LoanAmount > 1000000)
                    ModelState.AddModelError("", "Personal loan maximum amount is ₹10,00,000");

                if (model.TenureYears > 5)
                    ModelState.AddModelError("TenureYears", "Personal loan maximum tenure is 5 years");
            }

            if (model.LoanType == "Home")
            {
                if (model.LoanAmount > 10000000)
                    ModelState.AddModelError("", "Home loan maximum amount is ₹1 Crore");

                if (model.TenureYears > 30)
                    ModelState.AddModelError("TenureYears", "Home loan maximum tenure is 30 years");
            }

            if (model.LoanType == "Vehicle")
            {
                if (model.LoanAmount > 1500000)
                    ModelState.AddModelError("", "Car loan maximum amount is ₹15,00,000");

                if (model.TenureYears > 7)
                    ModelState.AddModelError("TenureYears", "Car loan maximum tenure is 7 years");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await _httpClient.PostAsJsonAsync(
                "api/Loan/apply",
                model
            );

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoanResult>();

                return View("Success", result);
            }

            ModelState.AddModelError("", "Loan application failed");

            return View(model);
        }
    }
}
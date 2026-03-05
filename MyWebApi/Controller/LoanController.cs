
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Models;
using MyWebApi.Services;
using MyWebApi.Data;
using Microsoft.EntityFrameworkCore;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoanController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoanController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("apply")]
    public async Task<IActionResult> ApplyLoan(LoanRequest request)
    {
        // Eligibility Check
        if (request.Age < 21 || request.Age > 60 ||
            request.Income < 20000 || request.Cibil < 700)
        {
            return BadRequest(new
            {
                Status = "Rejected",
                Message = "Not Eligible ❌"
            });
        }

        var existingLoans = await _context.Loans
            .Include(l => l.Customer)
            .Where(l => l.Customer.AadharNumber == request.AadharNumber)
            .ToListAsync();

        if (existingLoans.Count >= 2)
        {
            return BadRequest(new
            {
                Status = "Rejected",
                Message = "Customer already has 2 loans."
            });
        }

        bool sameLoanType = existingLoans
            .Any(l => l.LoanType == request.LoanType);

        if (sameLoanType)
        {
            return BadRequest(new
            {
                Status = "Rejected",
                Message = "Customer already has this loan type."
            });
        }


        Loan loanCalculation = request.LoanType switch
        {
            "Home" => new HomeLoan(request.LoanAmount, request.TenureYears),
            "Personal" => new PersonalLoan(request.LoanAmount, request.TenureYears),
            "Vehicle" => new VehicleLoan(request.LoanAmount, request.TenureYears),
            _ => throw new Exception("Invalid Loan Type")
        };

        loanCalculation.CalculateInterest();
        double emi = loanCalculation.CalculateEMI();

       var customer = await _context.Customers
    .FirstOrDefaultAsync(c => c.AadharNumber == request.AadharNumber);

        if (customer == null)
        {
            customer = new CustomerEntity
            {
                CustomerName = request.CustomerName,
                PhoneNumber = request.PhoneNumber,
                Age = request.Age,
                Income = request.Income,
                Cibil = request.Cibil,
                Gender = request.Gender,
                AadharNumber = request.AadharNumber
            };

            _context.Customers.Add(customer);
        }

        var loanEntity = new LoanEntity
        {
            Customer = customer,
            LoanType = request.LoanType,
            LoanAmount = request.LoanAmount,
            TenureYears = request.TenureYears,
            InterestRate = loanCalculation.InterestRate,
            EMI = emi,
            ApplicationDate = DateTime.UtcNow,
            Status = "Approved"
        };

        _context.Loans.Add(loanEntity);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new
            {
                Status = "Rejected",
                Message = "Aadhaar number already exists."
            });
        }

        return Ok(new
        {
            Status = "Approved 🎉",
            InterestRate = loanCalculation.InterestRate,
            EMI = emi
        });
    }
}


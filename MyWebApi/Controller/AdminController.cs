using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebApi.Data;
using MyWebApi.Models;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

   
    [HttpPost("login")]
    public async Task<IActionResult> Login(AdminLoginRequest request)
    {
        var admin = await _context.Admins
            .FirstOrDefaultAsync(a => a.AdminName == request.Username
                                   && a.Password == request.Password);

        if (admin == null)
        {
            return Unauthorized("Invalid username or password");
        }

        return Ok("Login Successful");
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var totalLoans = await _context.Loans.CountAsync();

        var homeLoans = await _context.Loans
            .CountAsync(l => l.LoanType == "Home");

        var vehicleLoans = await _context.Loans
            .CountAsync(l => l.LoanType == "Vehicle");

        var personalLoans = await _context.Loans
            .CountAsync(l => l.LoanType == "Personal");

        return Ok(new
        {
            TotalLoans = totalLoans,
            HomeLoans = homeLoans,
            VehicleLoans = vehicleLoans,
            PersonalLoans = personalLoans
        });
    }

   
    [HttpGet("loans/by-type")]
    public async Task<IActionResult> GetLoansByType(string loanType)
    {
        var loans = await _context.Loans
            .Include(l => l.Customer)
            .Where(l => l.LoanType == loanType)
            .Select(l => new
            {
                l.Id,
                CustomerName = l.Customer.CustomerName,
                PhoneNumber = l.Customer.PhoneNumber,
                l.LoanType,
                l.LoanAmount,
                l.TenureYears,
                l.InterestRate,
                Emi = l.EMI,
                l.ApplicationDate,
                l.Status
            })
            .ToListAsync();

        return Ok(loans);
    }


    [HttpGet("loans/by-aadhar")]
    public async Task<IActionResult> GetLoanByAadhar(string aadharNumber)
    {
        var loans = await _context.Loans
        .Include(l => l.Customer)
        .Where(l => l.Customer.AadharNumber == aadharNumber)
        .Select(l => new
        {
            l.Id,
            CustomerName = l.Customer.CustomerName,
            PhoneNumber = l.Customer.PhoneNumber,
            l.LoanType,
            l.LoanAmount,
            l.TenureYears,
            l.InterestRate,
            Emi = l.EMI,
            l.ApplicationDate,
            l.Status
        })
        .ToListAsync();

    if (!loans.Any())
        return NotFound("No loans found for this Aadhaar");

    return Ok(loans);
    }
}
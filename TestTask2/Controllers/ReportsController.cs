using Data;
using Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestTask2.Models;

namespace TestTask2.Controllers
{
    public class ReportsController : Controller
    {
        private readonly WebDbContext _context;

        public ReportsController(WebDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var files = await _context.TrialBalanceFiles
                .OrderByDescending(f => f.LoadDate)
                .Select(f => new ReportIndexViewModel 
                {
                    Id = f.Id,
                    BankName = f.BankName,
                    Period = $"{f.StartDate:dd.MM.yyyy} - {f.EndDate:dd.MM.yyyy}",
                    LoadDate = f.LoadDate
                })
                .ToListAsync();

            return View(files);
        }

        public async Task<IActionResult> Details(int id)
        {
            var file = await _context.TrialBalanceFiles.FindAsync(id);
            if (file == null)
            {
                return NotFound();
            }

            var reportViewModel = new ReportViewModel
            {
                BankName = file.BankName,
                Period = $"за период с {file.StartDate:dd.MM.yyyy} по {file.EndDate:dd.MM.yyyy}"
            };

            var entriesForReport = await _context.BalanceEntries
                .Where(be => be.TrialBalanceFileId == id)
                .Include(be => be.Account)
                    .ThenInclude(acc => acc.Parent)
                .ToListAsync();

            var sortedEntries = entriesForReport.OrderBy(e => e.Account.Id);

            Account currentClass = null;

            foreach (var entry in sortedEntries)
            {
                var entryClass = entry.Account.Parent;

                if (entryClass != null && entryClass != currentClass)
                {
                    currentClass = entryClass;
                    reportViewModel.Rows.Add(new ReportRowViewModel
                    {
                        IsClass = true,
                        AccountName = currentClass.AccountName
                    });
                }

                reportViewModel.Rows.Add(new ReportRowViewModel
                {
                    AccountNumber = entry.Account.AccountNumber,
                    IsSummary = entry.Account.IsSummary,
                    OpeningBalanceActive = entry.OpeningBalanceActive,
                    OpeningBalancePassive = entry.OpeningBalancePassive,
                    TurnoverDebit = entry.TurnoverDebit,
                    TurnoverCredit = entry.TurnoverCredit,
                    ClosingBalanceActive = entry.ClosingBalanceActive,
                    ClosingBalancePassive = entry.ClosingBalancePassive
                });
            }

            return View(reportViewModel);
        }
    }
}

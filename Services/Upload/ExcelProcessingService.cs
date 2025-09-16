using Data;
using Data.Models;
using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Services.Upload;

namespace TestTask2.Services
{
    public class ExcelProcessingService : IExcelProcessingService
    {
        private readonly WebDbContext _context;

        public ExcelProcessingService(WebDbContext context)
        {
            _context = context;
        }

        public async Task ProcessExcelFileAsync(Stream fileStream)
        {
            ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization"); 

            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();

            _context.ChangeTracker.Clear();

            var dateParts = worksheet.Cells["A3"].Text.Split(' ');
            var report = new TrialBalanceFile
            {
                BankName = worksheet.Cells["A1"].Text,
                StartDate = DateTime.ParseExact(dateParts[3], "dd.MM.yyyy", null),
                EndDate = DateTime.ParseExact(dateParts[5], "dd.MM.yyyy", null),
                Currency = "RUB",
                LoadDate = DateTime.UtcNow
            };
            _context.TrialBalanceFiles.Add(report);

            Account currentClass = null;    

            for (int row = 9; row <= worksheet.Dimension.End.Row; row++)
            {
                var cellValueA = worksheet.Cells[row, 1].Text.Trim();
                if (string.IsNullOrEmpty(cellValueA)) continue;

                if (cellValueA.StartsWith("КЛАСС"))
                {
                    string className = cellValueA;
                    string classNumber = new string(className.SkipWhile(c => !char.IsDigit(c)).TakeWhile(char.IsDigit).ToArray());
                    if (string.IsNullOrEmpty(classNumber)) continue;

                    currentClass = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == classNumber);
                    if (currentClass == null)
                    {
                        currentClass = new Account
                        {
                            AccountNumber = classNumber,
                            AccountName = className,
                            IsSummary = true,
                            ParentId = null
                        };
                        _context.Accounts.Add(currentClass);
                        await _context.SaveChangesAsync();
                    }
                    continue;
                }

                var accountNumberStr = cellValueA;
                Account account = null;

                if (accountNumberStr == "ПО КЛАССУ")
                {
                    account = new Account
                    {
                        AccountNumber = accountNumberStr,
                        AccountName = "",
                        IsSummary = true,
                        ParentId = currentClass.Id
                    };
                    _context.Accounts.Add(account);
                }
                else 
                {
                    account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == accountNumberStr);
                    if (account == null)
                    {
                        account = new Account
                        {
                            AccountNumber = accountNumberStr,
                            AccountName = "",
                            IsSummary = worksheet.Cells[row, 1].Style.Font.Bold,
                            ParentId = currentClass.Id
                        };
                        _context.Accounts.Add(account);
                    }
                    else
                    {
                        account.ParentId = currentClass.Id;
                    }
                }

                var balanceEntry = new BalanceEntry
                {
                    TrialBalanceFile = report,
                    Account = account,
                    OpeningBalanceActive = ParseDecimal(worksheet.Cells[row, 2].Value),
                    OpeningBalancePassive = ParseDecimal(worksheet.Cells[row, 3].Value),
                    TurnoverDebit = ParseDecimal(worksheet.Cells[row, 4].Value),
                    TurnoverCredit = ParseDecimal(worksheet.Cells[row, 5].Value),
                    ClosingBalanceActive = ParseDecimal(worksheet.Cells[row, 6].Value),
                    ClosingBalancePassive = ParseDecimal(worksheet.Cells[row, 7].Value)
                };
                _context.BalanceEntries.Add(balanceEntry);
            }

            await _context.SaveChangesAsync();
        }

        private decimal ParseDecimal(object value)
        {
            if (value == null) return 0;
            return decimal.TryParse(value.ToString(), out var result) ? result : 0;
        }
    }
}
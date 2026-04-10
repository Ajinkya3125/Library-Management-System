using Microsoft.EntityFrameworkCore;
using LibrarySystem.API.Models;
using LibrarySystem.Shared.Data;
using YourProject.DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LibrarySystem.API.Services
{
    public class CirculationService : ICirculationService
    {
        private readonly LibraryContext _context;

        public CirculationService(LibraryContext context) 
        {
            _context = context;
        }

        public async Task<LoanTransaction> IssueBook(int bookId, int memberId)
        {
            var member = await _context.Members
                .Include(m => m.MemberType)
                .Include(m => m.Transactions)
                .FirstOrDefaultAsync(m => m.Id == memberId);

            var book = await _context.Books.FindAsync(bookId);

            // Logic Validations
            if (book == null || book.Status != "Available")
                throw new Exception("Book is not available for borrowing.");

            if (member == null || !member.IsActive || member.ExpiryDate <= DateTime.Today)
                throw new Exception("Member account is inactive or expired.");

            // Verify ActiveTransactionsCount < MemberType.MaxBooks
            var activeLoansCount = member.Transactions.Count(t => !t.IsReturned);
            if (activeLoansCount >= member.MemberType.MaxBooks)
                throw new Exception("Member has reached the maximum borrowing limit.");

            var transaction = new LoanTransaction
            {
                BookId = bookId,
                MemberId = memberId,
                IssueDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(member.MemberType.BorrowDays),
                IsReturned = false
            };

            book.Status = "Borrowed";
            _context.LoanTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            return transaction;
        }

        public async Task<ReturnResultDto> ReturnBook(int bookId)
        {
            var transaction = await _context.LoanTransactions
                .Include(t => t.Member)
                .ThenInclude(m => m.MemberType)
                .FirstOrDefaultAsync(t => t.BookId == bookId && !t.IsReturned);

            if (transaction == null) throw new Exception("Active transaction not found.");

            var today = DateTime.Today;
            decimal fine = 0;

            // Calculate Fine: OverdueDays = (Today - DueDate)
            if (today > transaction.DueDate)
            {
                int overdueDays = (today - transaction.DueDate).Days;
                fine = overdueDays * transaction.Member.MemberType.DailyFine;
            }

            transaction.ReturnDate = today;
            transaction.FineAmount = fine;
            transaction.IsReturned = true;

            var book = await _context.Books.FindAsync(bookId);
            if (book != null) book.Status = "Available";

            await _context.SaveChangesAsync();

            return new ReturnResultDto 
            { 
                TransactionId = transaction.Id, 
                FineAmount = fine, 
                Status = "Returned" 
            };
        }
    }
}
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers
{
    [Authorize(Roles = "Student")]
    public class BorrowRecordsController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowRecordsController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Borrow History
        public async Task<IActionResult> Index()
        {
            var borrowRecords = await _context.BorrowRecords12
                .Include(b => b.Book)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

            return View(borrowRecords);
        }

      // GET: BorrowRecords/Return/5
public async Task<IActionResult> Return(int? id)
{
    if (id == null)
        return NotFound();

    var record = await _context.BorrowRecords12
        .Include(b => b.Book)
        .FirstOrDefaultAsync(x => x.BorrowRecordId == id);

    if (record == null)
        return NotFound();

    if (record.ReturnDate != null)
    {
        TempData["Error"] = "This book has already been returned.";
        return View("~/Views/Shared/AlreadyReturned.cshtml");
    }

    var model = new ReturnViewModel
    {
        BorrowRecordId = record.BorrowRecordId,
        BookTitle = record.Book?.Title,
        BorrowerName = record.BorrowerName,
        BorrowDate = record.BorrowDate
    };

    return View(model);
}
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Return(ReturnViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    var record = await _context.BorrowRecords12
        .Include(b => b.Book)
        .FirstOrDefaultAsync(x => x.BorrowRecordId == model.BorrowRecordId);

    if (record == null)
        return NotFound();

    if (record.ReturnDate != null)
    {
        TempData["Error"] = "This book has already been returned.";
        return View("~/Views/Shared/AlreadyReturned.cshtml");
    }

    record.ReturnDate = DateTime.Now;

    if (record.Book != null)
    {
        record.Book.IsAvailable = true;
    }

    await _context.SaveChangesAsync();

    TempData["Success"] = "Book returned successfully.";

    return RedirectToAction(nameof(Index));
}
    }
}
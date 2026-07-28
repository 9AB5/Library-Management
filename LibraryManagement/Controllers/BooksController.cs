using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;


namespace LibraryManagement.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Books
        // GET: Books
public async Task<IActionResult> Index(string? searchQuery, int page = 1)
{
    int pageSize = 5;

    var booksQuery = _context.Books12.AsQueryable();

    // Searching
    if (!string.IsNullOrWhiteSpace(searchQuery))
    {
        searchQuery = searchQuery.Trim().ToLower();

        booksQuery = booksQuery.Where(b =>
            (b.Title != null && b.Title.ToLower().Contains(searchQuery)) ||
            (b.Author != null && b.Author.ToLower().Contains(searchQuery)) ||
            (b.ISBN != null && b.ISBN.ToLower().Contains(searchQuery))
        );
    }

    // Total Records
    int totalItems = await booksQuery.CountAsync();

    // Total Pages
    int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

    if (page < 1)
        page = 1;

    if (page > totalPages && totalPages > 0)
        page = totalPages;

    // Pagination
    var books = await booksQuery
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    var viewModel = new BookListViewModel
    {
        Books = books,
        SearchQuery = searchQuery,
        CurrentPage = page,
        TotalPages = totalPages
    };

    return View(viewModel);
}

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _context.Books12
                .FirstOrDefaultAsync(m => m.BookId == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Books12.Add(book);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Book added successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _context.Books12.FindAsync(id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.BookId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Book updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books12.Any(e => e.BookId == book.BookId))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(book);
        }

        // GET: Books/Borrow/5
public async Task<IActionResult> Borrow(int? id)
{
    if (id == null)
        return NotFound();

    var book = await _context.Books12.FindAsync(id);

    if (book == null)
        return NotFound();

    if (!book.IsAvailable)
    {
        TempData["Error"] = "This book is already borrowed.";
        return View("~/Views/Shared/NotAvailable.cshtml");
    }

    var model = new BorrowViewModel
    {
        BookId = book.BookId,
        BookTitle = book.Title
    };

    return View(model);
}

       [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Borrow(BorrowViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    var book = await _context.Books12.FindAsync(model.BookId);

    if (book == null)
        return NotFound();

    if (!book.IsAvailable)
    {
        TempData["Error"] = "This book is already borrowed.";
return View("~/Views/Shared/NotAvailable.cshtml");
    }

    var borrowRecord = new BorrowRecord
    {
        BookId = model.BookId,
        BorrowerName = model.BorrowerName,
        BorrowerEmail = model.BorrowerEmail,
        Phone = model.Phone,
        BorrowDate = DateTime.Now
    };

    _context.BorrowRecords12.Add(borrowRecord);

    book.IsAvailable = false;

    await _context.SaveChangesAsync();

    TempData["Success"] = "Book borrowed successfully.";

    return RedirectToAction(nameof(Index));
}

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _context.Books12
                .FirstOrDefaultAsync(m => m.BookId == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books12.FindAsync(id);

            if (book == null)
                return NotFound();

            _context.Books12.Remove(book);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Book deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
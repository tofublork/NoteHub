using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoteHub.Data;
using NoteHub.Models;

namespace NoteHub.Pages.Notes
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Note Note { get; set; } = new Note();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Note.CreatedAt = DateTime.Now;
            Note.UpdatedAt = DateTime.Now;
            _context.Notes.Add(Note);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}

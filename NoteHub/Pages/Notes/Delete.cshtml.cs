using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoteHub.Data;
using NoteHub.Models;

namespace NoteHub.Pages.Notes
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Note Note { get; set; } = new Note();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
                return NotFound();

            Note = note;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var note = await _context.Notes.FindAsync(Note.Id);
            if (note != null)
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}

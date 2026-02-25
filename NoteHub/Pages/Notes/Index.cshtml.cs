using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NoteHub.Data;
using NoteHub.Models;

namespace NoteHub.Pages.Notes
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Note> Notes { get; set; } = new List<Note>();

        public async Task OnGetAsync()
        {
            Notes = await _context.Notes.OrderByDescending(n => n.UpdatedAt).ToListAsync();
        }
    }
}

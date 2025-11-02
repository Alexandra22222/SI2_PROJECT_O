using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.AktivnostPage
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Aktivnost Aktivnost { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Aktivnost = await _context.Aktivnost.FirstOrDefaultAsync(a => a.Id == id);
            if (Aktivnost == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var aktivnost = await _context.Aktivnost.FindAsync(id);
            if (aktivnost != null)
            {
                var zadatakId = aktivnost.ZadatakId;
                _context.Aktivnost.Remove(aktivnost);
                await _context.SaveChangesAsync();
                return RedirectToPage("./AktivnostPage", new { zadatakId });
            }

            return NotFound();
        }
    }
}

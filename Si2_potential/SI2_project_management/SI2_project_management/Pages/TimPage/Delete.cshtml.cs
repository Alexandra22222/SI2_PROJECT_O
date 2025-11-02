using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.TimPage
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Tim Tim { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Tim = await _context.Tim.FirstOrDefaultAsync(t => t.Id == id);
            if (Tim == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var tim = await _context.Tim.FindAsync(id);
            if (tim != null)
            {
                _context.Tim.Remove(tim);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./TimPage");
        }
    }
}

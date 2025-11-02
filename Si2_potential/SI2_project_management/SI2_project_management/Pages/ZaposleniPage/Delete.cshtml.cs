using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZaposleniPage
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Zaposleni Zaposleni { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Zaposleni = await _context.Zaposleni.FirstOrDefaultAsync(z => z.Id == id);

            if (Zaposleni == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var zaposleni = await _context.Zaposleni.FindAsync(Zaposleni.Id);

            if (zaposleni != null)
            {
                _context.Zaposleni.Remove(zaposleni);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./ZaposleniPage");
        }
    }
}

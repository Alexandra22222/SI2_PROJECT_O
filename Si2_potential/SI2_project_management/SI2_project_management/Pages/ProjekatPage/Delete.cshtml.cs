using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ProjekatPage
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Projekat Projekat { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Projekat = await _context.Projekat.FindAsync(id);

            if (Projekat == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var projekat = await _context.Projekat.FindAsync(id);

            if (projekat == null)
                return NotFound();

            _context.Projekat.Remove(projekat);
            await _context.SaveChangesAsync();

            // vraæa na glavnu listu projekata
            return RedirectToPage("./ProjekatPage");
        }
    }
}

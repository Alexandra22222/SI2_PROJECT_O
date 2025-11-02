using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ProjekatPage
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Projekat Projekat { get; set; } = new Projekat();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Projekat = await _context.Projekat.FindAsync(id);

            if (Projekat == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Obezbeðujemo da EF zna da se radi o postojeæem entitetu
            _context.Attach(Projekat).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Projekat.Any(e => e.Id == Projekat.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("./ProjekatPage");
        }
    }
}

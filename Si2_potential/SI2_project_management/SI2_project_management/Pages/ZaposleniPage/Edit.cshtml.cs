using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZaposleniPage
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Zaposleni Zaposleni { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Zaposleni = await _context.Zaposleni.FirstOrDefaultAsync(z => z.Id == id);

            if (Zaposleni == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var zaposleniIzBaze = await _context.Zaposleni.FindAsync(Zaposleni.Id);

            if (zaposleniIzBaze == null)
                return NotFound();

            // Ažuriraj vrednosti
            zaposleniIzBaze.Ime = Zaposleni.Ime;
            zaposleniIzBaze.Prezime = Zaposleni.Prezime;
            zaposleniIzBaze.RadniSati = Zaposleni.RadniSati;

            await _context.SaveChangesAsync();

            return RedirectToPage("./ZaposleniPage");
        }
    }
}

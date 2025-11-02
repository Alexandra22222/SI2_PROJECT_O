using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.AktivnostPage
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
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

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var aktivnostIzBaze = await _context.Aktivnost.FindAsync(Aktivnost.Id);
            if (aktivnostIzBaze == null)
                return NotFound();

            aktivnostIzBaze.Ime = Aktivnost.Ime;
            aktivnostIzBaze.VremeZaRad = Aktivnost.VremeZaRad;
            aktivnostIzBaze.StatusZavrsetka = Aktivnost.StatusZavrsetka;

            await _context.SaveChangesAsync();

            return RedirectToPage("./AktivnostPage", new { zadatakId = aktivnostIzBaze.ZadatakId });
        }
    }
}

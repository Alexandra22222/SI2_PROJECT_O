using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.TimPage
{
    public class DodajZaposlenogPageModel : PageModel
    {
        private readonly AppDbContext _context;

        public DodajZaposlenogPageModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Tim Tim { get; set; }

        [BindProperty]
        public int ZaposleniId { get; set; }

        public SelectList ZaposleniSelectList { get; set; }

        public async Task<IActionResult> OnGetAsync(int timId)
        {
            Tim = await _context.Tim.FirstOrDefaultAsync(t => t.Id == timId);
            if (Tim == null)
                return NotFound();

            // Svi zaposleni (možeš filtrirati ako želiš samo one bez tima)
            var zaposleni = await _context.Zaposleni
                .OrderBy(z => z.Prezime)
                .ThenBy(z => z.Ime)
                .ToListAsync();

            ZaposleniSelectList = new SelectList(zaposleni, "Id", "Ime");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Tim == null || Tim.Id == 0 || ZaposleniId == 0)
            {
                ModelState.AddModelError("", "Morate izabrati zaposlenog.");
                return Page();
            }

            // Proveri da li veæ postoji u tom timu
            bool postoji = await _context.TimZaposleni
                .AnyAsync(tz => tz.TimId == Tim.Id && tz.ZaposleniId == ZaposleniId);

            if (!postoji)
            {
                _context.TimZaposleni.Add(new TimZaposleni
                {
                    TimId = Tim.Id,
                    ZaposleniId = ZaposleniId
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Details", new { id = Tim.Id });
        }
    }
}

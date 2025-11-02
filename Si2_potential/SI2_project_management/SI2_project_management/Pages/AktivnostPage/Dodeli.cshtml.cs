using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.AktivnostPage
{
    public class DodeliModel : PageModel
    {
        private readonly AppDbContext _context;

        public DodeliModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int ZaposleniId { get; set; }

        [BindProperty]
        public Aktivnost Aktivnost { get; set; } = new();

        public SelectList ZaposleniSelectList { get; set; }

        // 🔹 GET — prikaz forme
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Aktivnost = await _context.Aktivnost
                .Include(a => a.Zadatak)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (Aktivnost == null)
                return NotFound();

            // 🔹 Učitaj sve zaposlene (možeš filtrirati ako želiš kasnije)
            var zaposleni = await _context.Zaposleni
                .OrderBy(z => z.Prezime)
                .ThenBy(z => z.Ime)
                .ToListAsync();

            // 🔹 Dropdown prikazuje ID + ime
            ZaposleniSelectList = new SelectList(
                zaposleni.Select(z => new
                {
                    Id = z.Id,
                    ImePrezime = $"{z.Id} - {z.Ime} {z.Prezime}"
                }),
                "Id",
                "ImePrezime"
            );

            return Page();
        }

        // 🔹 POST — dodela aktivnosti zaposlenom
        public async Task<IActionResult> OnPostAsync()
        {
            if (Aktivnost == null || Aktivnost.Id == 0)
                return BadRequest("Neispravna aktivnost.");

            if (ZaposleniId == 0)
            {
                ModelState.AddModelError("ZaposleniId", "Morate izabrati zaposlenog.");
                await LoadDropdownAsync(Aktivnost.Id);
                return Page();
            }

            // 🔹 Proveri da li je već dodeljen
            bool postoji = await _context.AktivnostZaposleni
                .AnyAsync(az => az.IdAktivnosti == Aktivnost.Id && az.IdZaposlenog == ZaposleniId);

            if (!postoji)
            {
                _context.AktivnostZaposleni.Add(new AktivnostZaposleni
                {
                    IdAktivnosti = Aktivnost.Id,
                    IdZaposlenog = ZaposleniId
                });
                await _context.SaveChangesAsync();
            }

            // 🔹 Vrati nazad na AktivnostPage za odgovarajući zadatak
            var zadatakId = await _context.Aktivnost
                .Where(a => a.Id == Aktivnost.Id)
                .Select(a => a.ZadatakId)
                .FirstOrDefaultAsync();

            return RedirectToPage("./AktivnostPage", new { zadatakId });
        }

        private async Task LoadDropdownAsync(int aktivnostId)
        {
            var zaposleni = await _context.Zaposleni
                .OrderBy(z => z.Prezime)
                .ThenBy(z => z.Ime)
                .ToListAsync();

            ZaposleniSelectList = new SelectList(
                zaposleni.Select(z => new
                {
                    Id = z.Id,
                    ImePrezime = $"{z.Id} - {z.Ime} {z.Prezime}"
                }),
                "Id",
                "ImePrezime"
            );
        }
    }
}

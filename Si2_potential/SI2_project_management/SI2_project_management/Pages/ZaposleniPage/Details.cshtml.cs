using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZaposleniPage
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Zaposleni Zaposleni { get; set; } = default!;
        public List<ZadatakZaposleni> ZadaciZaZaposlenog { get; set; } = new();
        public List<AktivnostZaposleni> AktivnostiZaZaposlenog { get; set; } = new();

        // 🔹 Dodato
        public List<TimZaposleni> TimoviZaposlenog { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Zaposleni = await _context.Zaposleni
                .FirstOrDefaultAsync(z => z.Id == id);

            if (Zaposleni == null)
                return NotFound();

            ZadaciZaZaposlenog = await _context.ZadatakZaposleni
                .Include(zz => zz.Zadatak)
                .Where(zz => zz.IdZaposlenog == id)
                .ToListAsync();

            AktivnostiZaZaposlenog = await _context.AktivnostZaposleni
                .Include(az => az.Aktivnost)
                .Where(az => az.IdZaposlenog == id)
                .ToListAsync();

            // 🔹 Učitavanje svih timova iz TimZaposleni
            TimoviZaposlenog = await _context.TimZaposleni
                .Include(tz => tz.Tim)
                .Where(tz => tz.ZaposleniId == id)
                .ToListAsync();

            return Page();
        }
    }
}

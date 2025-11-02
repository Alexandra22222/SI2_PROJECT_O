using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZaposleniPage
{
    public class ZaposleniMesecnoModel : PageModel
    {
        private readonly AppDbContext _context;

        public ZaposleniMesecnoModel(AppDbContext context)
        {
            _context = context;
        }

        public Zaposleni Zaposleni { get; set; }

        public List<ZadatakZaposleni> ZadaciZaZaposlenog { get; set; } = new();
        public List<AktivnostZaposleni> AktivnostiZaZaposlenog { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var danas = DateTime.Now;
            var mesecDanaKasnije = danas.AddDays(30);

            Zaposleni = await _context.Zaposleni.FindAsync(id);

            if (Zaposleni == null)
                return NotFound();

            ZadaciZaZaposlenog = await _context.ZadatakZaposleni
                .Include(zz => zz.Zadatak)
                .Where(zz =>
                    zz.IdZaposlenog == id &&
                    zz.Zadatak.DatumPravljenja.AddDays((double)zz.Zadatak.VremeZaRad) <= mesecDanaKasnije)
                .ToListAsync();

            AktivnostiZaZaposlenog = await _context.AktivnostZaposleni
                .Include(az => az.Aktivnost)
                .Where(az =>
                    az.IdZaposlenog == id &&
                    az.Aktivnost.DatumPravljenja.AddDays((double)az.Aktivnost.VremeZaRad) <= mesecDanaKasnije)
                .ToListAsync();

            return Page();
        }
    }
}

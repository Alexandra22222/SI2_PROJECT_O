using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZadatakPage
{
    public class DodeliModel : PageModel
    {
        private readonly AppDbContext _context;

        public DodeliModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int ZadatakId { get; set; }

        [BindProperty]
        public int ZaposleniId { get; set; }

        public int RadniPaketId { get; set; }

        public SelectList ZaposleniLista { get; set; }

        public async Task<IActionResult> OnGetAsync(int zadatakId)
        {
            var zadatak = await _context.Zadatak
                .Include(z => z.RadniPaket)
                .FirstOrDefaultAsync(z => z.Id == zadatakId);

            if (zadatak == null)
                return NotFound();

            ZadatakId = zadatakId;
            RadniPaketId = zadatak.RadniPaketId;

            var zaposleni = await _context.Zaposleni
                .OrderBy(z => z.Prezime)
                .ThenBy(z => z.Ime)
                .ToListAsync();

            ZaposleniLista = new SelectList(zaposleni, "Id", "Ime");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ZaposleniId == 0)
            {
                ModelState.AddModelError("ZaposleniId", "Morate izabrati zaposlenog.");
                return Page();
            }

            // Provera da li veæ postoji veza
            bool postoji = await _context.ZadatakZaposleni
                .AnyAsync(zz => zz.IdZadatka == ZadatakId && zz.IdZaposlenog == ZaposleniId);

            if (!postoji)
            {
                var novaVeza = new ZadatakZaposleni
                {
                    IdZadatka = ZadatakId,
                    IdZaposlenog = ZaposleniId
                };

                _context.ZadatakZaposleni.Add(novaVeza);
                await _context.SaveChangesAsync();
            }

            // Vraæanje na listu zadataka za odgovarajuæi radni paket
            var radniPaketId = await _context.Zadatak
                .Where(z => z.Id == ZadatakId)
                .Select(z => z.RadniPaketId)
                .FirstOrDefaultAsync();

            return RedirectToPage("./ZadatakPage", new { radniPaketId });
        }
    }
}

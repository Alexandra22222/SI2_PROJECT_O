using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.RadniPaketPage
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public RadniPaket RadniPaket { get; set; } = new RadniPaket();

        public int MaxVremeZaRad { get; set; }

        public Projekat Projekat { get; set; }

        public async Task<IActionResult> OnGetAsync(int projekatId)
        {
            Projekat = await _context.Projekat.FindAsync(projekatId);
            if (Projekat == null)
                return NotFound();

            // Maksimalno trajanje = preostali dani do kraja projekta
            var krajProjekta = Projekat.DatumPravljenja.AddDays((double)Projekat.VremeZaRad);
            MaxVremeZaRad = (int)Math.Max((krajProjekta - DateTime.Now).TotalDays, 1);

            // Postavi automatske vrednosti
            RadniPaket = new RadniPaket
            {
                ProjekatId = projekatId,
                DatumPravljenja = DateTime.Now,
                StatusZavrsetka = false
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var projekat = await _context.Projekat.FindAsync(RadniPaket.ProjekatId);
            if (projekat == null)
                return NotFound();

            // Maksimalni dozvoljeni broj dana
            var krajProjekta = projekat.DatumPravljenja.AddDays((double)projekat.VremeZaRad);
            var maxVreme = (int)Math.Max((krajProjekta - DateTime.Now).TotalDays, 1);

            if (RadniPaket.VremeZaRad > maxVreme)
            {
                ModelState.AddModelError("RadniPaket.VremeZaRad", $"Vreme za rad ne može biti duže od {maxVreme} dana.");
                return Page();
            }

            RadniPaket.DatumPravljenja = DateTime.Now;
            RadniPaket.StatusZavrsetka = false;

            _context.RadniPaket.Add(RadniPaket);
            await _context.SaveChangesAsync();

            return RedirectToPage("./RadniPaketPage", new { projekatId = RadniPaket.ProjekatId });

        }
    }
}

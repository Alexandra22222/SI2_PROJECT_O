using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.RadniPaketPage
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public RadniPaket RadniPaket { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            RadniPaket = await _context.RadniPaket.FindAsync(id);

            if (RadniPaket == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            System.Diagnostics.Debug.WriteLine("✅ OnPostAsync pozvan!");

            if (!ModelState.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("❌ ModelState nije validan!");
                foreach (var kvp in ModelState)
                {
                    foreach (var err in kvp.Value.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"⚠️ Field: {kvp.Key} → {err.ErrorMessage}");
                    }
                }
                return Page();
            }

            var paket = await _context.RadniPaket.FindAsync(RadniPaket.Id);
            if (paket == null)
                return NotFound();

            // ✅ Ažuriraj vrednosti (bez menjanja datuma)
            paket.Ime = RadniPaket.Ime;
            paket.VremeZaRad = RadniPaket.VremeZaRad;
            paket.StatusZavrsetka = RadniPaket.StatusZavrsetka;

            await _context.SaveChangesAsync();
            System.Diagnostics.Debug.WriteLine("💾 Promene uspešno sačuvane!");

            return RedirectToPage("./RadniPaketPage", new { projekatId = paket.ProjekatId });
        }
    }
}

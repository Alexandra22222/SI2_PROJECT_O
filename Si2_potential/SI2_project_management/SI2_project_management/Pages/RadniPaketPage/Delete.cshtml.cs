using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.RadniPaketPage
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public RadniPaket RadniPaket { get; set; } = default!;

        // 🔹 Prikaz stranice za potvrdu brisanja
        public async Task<IActionResult> OnGetAsync(int id)
        {
            RadniPaket = await _context.RadniPaket
                .Include(rp => rp.Projekat)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (RadniPaket == null)
                return NotFound();

            return Page();
        }

        // 🔹 Potvrda brisanja
        public async Task<IActionResult> OnPostAsync()
        {
            var paket = await _context.RadniPaket
                .FirstOrDefaultAsync(r => r.Id == RadniPaket.Id);

            if (paket == null)
                return NotFound();

            // 🟢 Sačuvaj projekatId pre brisanja
            int projekatId = paket.ProjekatId;

            _context.RadniPaket.Remove(paket);
            await _context.SaveChangesAsync();

            // 🟢 Vrati korisnika na listu radnih paketa za taj projekat
            return RedirectToPage("./RadniPaketPage", new { projekatId });
        }
    }
}

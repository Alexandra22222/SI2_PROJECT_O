using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SI2_project_management.Pages.AktivnostPage
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Aktivnost Aktivnost { get; set; } = new Aktivnost();

        public int ZadatakId { get; set; }
        public string ZadatakIme { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int zadatakId)
        {
            ZadatakId = zadatakId;

            var zadatak = await _context.Zadatak.FindAsync(zadatakId);
            if (zadatak == null)
                return NotFound();

            ZadatakIme = zadatak.Ime;
            Aktivnost.ZadatakId = zadatakId;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Aktivnost.DatumPravljenja = DateTime.Now;
            Aktivnost.StatusZavrsetka = false;

            _context.Aktivnost.Add(Aktivnost);
            await _context.SaveChangesAsync();

            return RedirectToPage("./AktivnostPage", new { zadatakId = Aktivnost.ZadatakId });
        }
    }
}

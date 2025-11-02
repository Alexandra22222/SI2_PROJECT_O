using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZadatakPage
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Zadatak Zadatak { get; set; } = new Zadatak();

        public void OnGet(int radniPaketId)
        {
            Zadatak.RadniPaketId = radniPaketId;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Zadatak.DatumPravljenja = DateTime.Now;
            Zadatak.StatusZavrsetka = false;

            _context.Zadatak.Add(Zadatak);
            await _context.SaveChangesAsync();

            return RedirectToPage("./ZadatakPage", new { radniPaketId = Zadatak.RadniPaketId });
        }
    }
}


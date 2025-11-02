using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace SI2_project_management.Pages.ProjekatPage
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Projekat Projekat { get; set; } = new Projekat();

        public IActionResult OnGet()
        {
            Projekat.DatumPravljenja = DateTime.Now;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine(" OnPostAsync triggered!");
            System.Diagnostics.Debug.WriteLine(" OnPostAsync triggered!");

            if (!ModelState.IsValid)
            {
                foreach (var entry in ModelState)
                {
                    foreach (var error in entry.Value.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Greška u '{entry.Key}': {error.ErrorMessage}");
                    }
                }
                return Page();
            }

            Projekat.DatumPravljenja = DateTime.Now;
            _context.Projekat.Add(Projekat);
            await _context.SaveChangesAsync();

            Console.WriteLine(" Projekat dodat: " + Projekat.Ime);
            return RedirectToPage("./ProjekatPage"); // ← promeni ako tvoja lista nije Index
        }
    }
}




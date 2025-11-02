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

namespace SI2_project_management.Pages.TimPage
{
    public class DodeliModel : PageModel
    {
        private readonly AppDbContext _context;

        public DodeliModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int TimId { get; set; }

        [BindProperty]
        public int EntitetId { get; set; } // npr. ProjekatId, AktivnostId, itd.

        public SelectList TimoviSelectList { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            EntitetId = id;

            var timovi = await _context.Tim.ToListAsync();

            TimoviSelectList = new SelectList(timovi, "Id", "Ime");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Primer: ako dodeljujemo tim Projektu
            var projekat = await _context.Projekat.FirstOrDefaultAsync(p => p.Id == EntitetId);

            if (projekat == null)
                return NotFound();

            projekat.TimId = TimId;

            await _context.SaveChangesAsync();

            return RedirectToPage("./ProjekatPage");
        }
    }
}

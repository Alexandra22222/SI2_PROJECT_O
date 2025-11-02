using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZadatakPage
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Zadatak Zadatak { get; set; } = new Zadatak();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Zadatak = await _context.Zadatak.FirstOrDefaultAsync(z => z.Id == id);

            if (Zadatak == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var original = await _context.Zadatak.AsNoTracking().FirstOrDefaultAsync(z => z.Id == Zadatak.Id);
            if (original == null)
                return NotFound();

            // Zadrži originalni datum
            Zadatak.DatumPravljenja = original.DatumPravljenja;

            _context.Attach(Zadatak).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("./ZadatakPage", new { radniPaketId = Zadatak.RadniPaketId });
        }
    }
}

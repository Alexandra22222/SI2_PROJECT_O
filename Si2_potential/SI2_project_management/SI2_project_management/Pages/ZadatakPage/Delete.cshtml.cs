using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZadatakPage
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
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
            var zadatak = await _context.Zadatak.FindAsync(Zadatak.Id);

            if (zadatak != null)
            {
                int radniPaketId = zadatak.RadniPaketId;
                _context.Zadatak.Remove(zadatak);
                await _context.SaveChangesAsync();

                return RedirectToPage("./ZadatakPage", new { radniPaketId });
            }

            return NotFound();
        }
    }
}

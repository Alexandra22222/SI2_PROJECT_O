using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ProjekatPage
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Projekat Projekat { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Projekat = await _context.Projekat
                .Include(p => p.Tim) // Uèitavamo povezani tim
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Projekat == null)
                return NotFound();

            return Page();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.TimPage
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Tim Tim { get; set; }
        public List<TimZaposleni> Clanovi { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Tim = await _context.Tim.FirstOrDefaultAsync(t => t.Id == id);
            if (Tim == null)
                return NotFound();

            Clanovi = await _context.TimZaposleni
                .Include(tz => tz.Zaposleni)
                .Where(tz => tz.TimId == id)
                .ToListAsync();

            return Page();
        }
    }
}

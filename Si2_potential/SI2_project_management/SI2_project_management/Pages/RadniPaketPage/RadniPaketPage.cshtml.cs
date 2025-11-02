using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.RadniPaketPage
{
    public class RadniPaketPageModel : PageModel
    {
        private readonly AppDbContext _context;

        public RadniPaketPageModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<RadniPaket> RadniPaketi { get; set; } = new List<RadniPaket>();
        public Projekat Projekat { get; set; }

        public async Task OnGetAsync(int projekatId)
        {
            Projekat = await _context.Projekat
                .Include(p => p.Tim)
                .FirstOrDefaultAsync(p => p.Id == projekatId);

            if (Projekat != null)
            {
                RadniPaketi = await _context.RadniPaket
                    .Where(rp => rp.ProjekatId == projekatId)
                    .Include(rp => rp.Projekat)
                    .ToListAsync();
            }
        }
    }
}

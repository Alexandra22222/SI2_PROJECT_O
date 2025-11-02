using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZaposleniPage
{
    public class ZaposleniModel : PageModel
    {
        private readonly AppDbContext _context;

        public ZaposleniModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Zaposleni> Zaposleni { get; set; } = new List<Zaposleni>();

        public async Task OnGetAsync()
        {
            Zaposleni = await _context.Zaposleni
                .Include(z => z.Tim)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

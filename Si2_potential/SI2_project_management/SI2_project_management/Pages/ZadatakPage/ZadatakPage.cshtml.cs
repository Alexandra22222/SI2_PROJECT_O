using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ZadatakPage
{
    public class ZadatakPageModel : PageModel
    {
        private readonly AppDbContext _context;

        public ZadatakPageModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Zadatak> Zadaci { get; set; } = new List<Zadatak>();
        public int RadniPaketId { get; set; }
        public string RadniPaketIme { get; set; }

        public async Task OnGetAsync(int radniPaketId)
        {
            RadniPaketId = radniPaketId;

            var paket = await _context.RadniPaket.FirstOrDefaultAsync(r => r.Id == radniPaketId);
            RadniPaketIme = paket?.Ime ?? "Nepoznat paket";

            Zadaci = await _context.Zadatak
                .Where(z => z.RadniPaketId == radniPaketId)
                .OrderBy(z => z.DatumPravljenja)
                .ToListAsync();
        }
    }
}

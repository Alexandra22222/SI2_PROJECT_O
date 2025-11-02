using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.AktivnostPage
{
    public class AktivnostPageModel : PageModel
    {
        private readonly AppDbContext _context;

        public AktivnostPageModel(AppDbContext context)
        {
            _context = context;
        }

        public int ZadatakId { get; set; }
        public int RadniPaketId { get; set; }
        public string ZadatakIme { get; set; } = string.Empty;
        public IList<Aktivnost> Aktivnosti { get; set; } = new List<Aktivnost>();

        public async Task OnGetAsync(int zadatakId)
        {
            ZadatakId = zadatakId;

            var zadatak = await _context.Zadatak
                .Include(z => z.RadniPaket)
                .FirstOrDefaultAsync(z => z.Id == zadatakId);

            if (zadatak != null)
            {
                ZadatakIme = zadatak.Ime;
                RadniPaketId = zadatak.RadniPaketId;
                Aktivnosti = await _context.Aktivnost
                    .Where(a => a.ZadatakId == zadatakId)
                    .ToListAsync();
            }
        }
    }
}

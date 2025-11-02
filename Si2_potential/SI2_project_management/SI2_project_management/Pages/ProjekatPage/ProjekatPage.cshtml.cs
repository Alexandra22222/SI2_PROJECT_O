using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using SI2_project_management.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.ProjekatPage
{
    public class ProjekatPageModel : PageModel
    {
        private readonly AppDbContext _context;

        public ProjekatPageModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Projekat> Projekat { get; set; } = new List<Projekat>();

        public async Task OnGetAsync()
        {
            Projekat = await _context.Projekat
                .Include(p => p.Tim)
                .ToListAsync();
        }
    }
}

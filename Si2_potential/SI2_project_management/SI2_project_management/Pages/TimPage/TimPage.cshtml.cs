using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SI2_project_management.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.TimPage
{
    public class TimModel : PageModel
    {
        private readonly AppDbContext _context;

        [BindProperty]
        public string SearchText { get; set; } = string.Empty;

        static bool reverseName = false;

        public TimModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Tim> Tim { get; set; } = new List<Tim>();

        public async Task OnGetAsync()
        {
            if (_context.Tim != null)
            {
                Tim = await _context.Tim.ToListAsync();
            }
        }

        public async void OnGetSortByName()
        {
            if (reverseName)
                Tim = await _context.Tim.OrderBy(t => t.Ime).ToListAsync();
            else
                Tim = await _context.Tim.OrderByDescending(t => t.Ime).ToListAsync();

            reverseName = !reverseName;
        }

        public async void OnPost()
        {
            if (string.IsNullOrEmpty(SearchText))
            {
                Tim = await _context.Tim.ToListAsync();
            }
            else
            {
                Tim = await _context.Tim
                    .Where(t => EF.Functions.Like(t.Ime, $"%{SearchText}%"))
                    .ToListAsync();
            }
        }
    }
}

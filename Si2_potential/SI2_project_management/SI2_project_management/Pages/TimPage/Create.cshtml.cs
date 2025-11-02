using SI2_project_management.Data;
using SI2_project_management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SI2_project_management.Data;
using System.Threading.Tasks;

namespace SI2_project_management.Pages.TimPage
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Tim Tim { get; set; } = new Tim();

        public IActionResult OnGet() => Page();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Tim.Add(Tim);
            await _context.SaveChangesAsync();

            return RedirectToPage("./TimPage");
        }
    }
}

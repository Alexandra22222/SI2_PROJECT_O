using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SI2_project_management.Models
{
    public class TimZaposleni
    {
        public int Id { get; set; }

        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]
        [Required]
        public int TimId { get; set; }
        public Tim Tim { get; set; }

        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]
        [Required]
        public int ZaposleniId { get; set; }
        public Zaposleni Zaposleni { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SI2_project_management.Models
{
    public class Tim
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Ime { get; set; }

        // Navigacija
        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]
        public ICollection<Zaposleni> Zaposleni { get; set; } = new List<Zaposleni>();
        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]
        public ICollection<Projekat> Projekat { get; set; } = new List<Projekat>();
    }
}

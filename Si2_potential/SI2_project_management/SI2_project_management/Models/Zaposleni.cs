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
    public class Zaposleni
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Ime { get; set; }

        [Required, MaxLength(100)]
        public string Prezime { get; set; }

        // Radni sati (npr. sati po nedelji ili dnevno, kako definišeš)
        public decimal RadniSati { get; set; }

        // FK na Tim (opciono)
        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]      // ⬅️ sprečava validaciju
        public int? IdTima { get; set; }
        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]      // ⬅️ sprečava validaciju
        public Tim? Tim { get; set; }

        // Many-to-many
        [ValidateNever]
        public ICollection<ZadatakZaposleni> ZadatakZaposleni { get; set; } = new List<ZadatakZaposleni>();
        [ValidateNever]
        public ICollection<AktivnostZaposleni> AktivnostZaposleni { get; set; } = new List<AktivnostZaposleni>();
    }
}

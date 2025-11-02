using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SI2_project_management.Models
{
    public class Aktivnost
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Ime { get; set; }

        public bool StatusZavrsetka { get; set; }

        public DateTime DatumPravljenja { get; set; }

        public decimal VremeZaRad { get; set; }

        // FK na Zadatak
        public int ZadatakId { get; set; }
        [ValidateNever]
        [BindNever]          // ⬅️ sprečava automatski binding
        public Zadatak? Zadatak { get; set; }

        // Many-to-many through AktivnostZaposleni
        [ValidateNever]
        public ICollection<AktivnostZaposleni> AktivnostZaposleni { get; set; } = new List<AktivnostZaposleni>();
    }
}

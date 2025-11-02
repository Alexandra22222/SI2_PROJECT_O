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
    public class Zadatak
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Ime { get; set; }

       
        public bool StatusZavrsetka { get; set; }

        public DateTime DatumPravljenja { get; set; }

        public decimal VremeZaRad { get; set; }

        // FK na RadniPaket


        public int RadniPaketId { get; set; }

        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]      // ⬅️ sprečava validaciju
        public RadniPaket? RadniPaket { get; set; }

        // Many-to-many through ZadatakZaposleni
        [ValidateNever]
        public ICollection<ZadatakZaposleni> ZadatakZaposleni { get; set; } = new List<ZadatakZaposleni>();

        // Navigacija ka Aktivnostima
        [ValidateNever]
        public ICollection<Aktivnost> Aktivnost { get; set; } = new List<Aktivnost>();
    }
}

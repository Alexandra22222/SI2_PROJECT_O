using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SI2_project_management.Models
{
    public class Projekat
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Ime { get; set; }

        public DateTime DatumPravljenja { get; set; }

        // Očekivano vreme rada u satima (možeš promeniti u danima ako želiš)
        public decimal VremeZaRad { get; set; }

        // FK na Tim koji vodi/odgovara za projekat (opciono)
        public int? TimId { get; set; }
        public Tim? Tim { get; set; }

        // Poslednji poznati status završetka (npr. "NotStarted", "InProgress", "Completed")

        public bool StatusZavrsetka { get; set; }

        // Navigacija
        public ICollection<RadniPaket> RadniPaket { get; set; } = new List<RadniPaket>();
    }
}


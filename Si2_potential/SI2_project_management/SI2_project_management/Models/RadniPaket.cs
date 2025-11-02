using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SI2_project_management.Models
{
    public class RadniPaket
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Ime { get; set; }

        public bool StatusZavrsetka { get; set; } = false;

        public DateTime DatumPravljenja { get; set; }

        public decimal VremeZaRad { get; set; }

        // FK na Projekat
        public int ProjekatId { get; set; }

        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]      // ⬅️ sprečava validaciju
        public Projekat? Projekat { get; set; }

        [ValidateNever]
        public ICollection<Zadatak> Zadatak { get; set; } = new List<Zadatak>();
    }
}


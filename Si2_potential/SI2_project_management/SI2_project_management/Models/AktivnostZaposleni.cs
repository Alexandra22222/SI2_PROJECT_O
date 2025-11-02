using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SI2_project_management.Models
{
    public class AktivnostZaposleni
    {
        public int Id { get; set; }

        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]
        public int IdZaposlenog { get; set; }
        [ValidateNever]
        public Zaposleni? Zaposleni { get; set; }
        [BindNever]          // ⬅️ sprečava automatski binding
        [ValidateNever]
        public int IdAktivnosti { get; set; }
        [ValidateNever]
        public Aktivnost Aktivnost { get; set; }
    }
}

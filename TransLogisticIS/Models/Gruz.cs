using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class Gruz
    {
        public Gruz()
        {
            TrassovyyList = new HashSet<TrassovyyList>();
        }

        public int IdGruza { get; set; }
        public string Opisanie { get; set; }
        public decimal? Ves { get; set; }
        public string Razmery { get; set; }
        public int? IdKategoriiGruza { get; set; }
        public string Status { get; set; }

        public virtual KategoriyaGruza IdKategoriiGruzaNavigation { get; set; }
        public virtual ICollection<TrassovyyList> TrassovyyList { get; set; }
    }
}

using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class KategoriyaGruza
    {
        public KategoriyaGruza()
        {
            Gruz = new HashSet<Gruz>();
        }

        public int IdKategoriiGruza { get; set; }
        public string Naimenovanie { get; set; }

        public virtual ICollection<Gruz> Gruz { get; set; }
    }
}

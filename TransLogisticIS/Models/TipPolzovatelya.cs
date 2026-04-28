using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class TipPolzovatelya
    {
        public TipPolzovatelya()
        {
            Polzovatel = new HashSet<Polzovatel>();
        }

        public int IdTipaPolzovatelya { get; set; }
        public string Naimenovanie { get; set; }

        public virtual ICollection<Polzovatel> Polzovatel { get; set; }
    }
}

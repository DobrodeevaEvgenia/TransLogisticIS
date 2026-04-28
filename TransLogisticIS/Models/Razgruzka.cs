using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class Razgruzka
    {
        public Razgruzka()
        {
            TrassovyyList = new HashSet<TrassovyyList>();
        }

        public int IdRazgruzki { get; set; }
        public DateTime? DataIVremya { get; set; }
        public string Adres { get; set; }

        public virtual ICollection<TrassovyyList> TrassovyyList { get; set; }
    }
}

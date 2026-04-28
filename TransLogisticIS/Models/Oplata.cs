using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class Oplata
    {
        public Oplata()
        {
            Marshrut = new HashSet<Marshrut>();
        }

        public int IdOplate { get; set; }
        public decimal Summa { get; set; }
        public DateTime Data { get; set; }
        public int? IdSposobaOplaty { get; set; }

        public virtual SposobOplaty IdSposobaOplatyNavigation { get; set; }
        public virtual ICollection<Marshrut> Marshrut { get; set; }
    }
}

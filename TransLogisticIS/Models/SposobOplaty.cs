using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class SposobOplaty
    {
        public SposobOplaty()
        {
            Oplata = new HashSet<Oplata>();
            Reys = new HashSet<Reys>();
        }

        public int IdSposobaOplaty { get; set; }
        public string Naimenovanie { get; set; }

        public virtual ICollection<Oplata> Oplata { get; set; }
        public virtual ICollection<Reys> Reys { get; set; }
    }
}

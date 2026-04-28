using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class TransportnoeSredstvo
    {
        public TransportnoeSredstvo()
        {
            Reys = new HashSet<Reys>();
            TrassovyyList = new HashSet<TrassovyyList>();
        }

        public int IdTransportnogoSredstva { get; set; }
        public int? IdMarki { get; set; }
        public string Model { get; set; }
        public string Gosznavato { get; set; }
        public decimal? Gruzopodemnost { get; set; }
        public int? IdStatusa { get; set; }
        public int? IdPolzovatelya { get; set; }
        public int? IdTipaPricepa { get; set; }

        public virtual Marka IdMarkiNavigation { get; set; }
        public virtual Polzovatel IdPolzovatelyaNavigation { get; set; }
        public virtual Status IdStatusaNavigation { get; set; }
        public virtual TipPricepa IdTipaPricepaNavigation { get; set; }
        public virtual ICollection<Reys> Reys { get; set; }
        public virtual ICollection<TrassovyyList> TrassovyyList { get; set; }
    }
}

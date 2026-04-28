using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class Marshrut
    {
        public Marshrut()
        {
            Reys = new HashSet<Reys>();
        }

        public int IdMarshruta { get; set; }
        public string Nazvanie { get; set; }
        public int? Dalnost { get; set; }
        public int? IdOplate { get; set; }
        public DateTime? DataIVremya { get; set; }
        public string Adres { get; set; }

        public virtual Oplata IdOplateNavigation { get; set; }
        public virtual ICollection<Reys> Reys { get; set; }
    }
}

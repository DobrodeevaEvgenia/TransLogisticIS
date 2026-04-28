using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class TrassovyyList
    {
        public int IdTrassovogoLista { get; set; }
        public string NomerTrassovogoLista { get; set; }
        public DateTime DataSostavleniya { get; set; }
        public int? IdRazgruzki { get; set; }
        public int? IdPogruzki { get; set; }
        public int? IdGruza { get; set; }
        public int? IdTransportnogoSredstva { get; set; }

        public virtual Gruz IdGruzaNavigation { get; set; }
        public virtual Pogruzka IdPogruzkiNavigation { get; set; }
        public virtual Razgruzka IdRazgruzkiNavigation { get; set; }
        public virtual TransportnoeSredstvo IdTransportnogoSredstvaNavigation { get; set; }
    }
}

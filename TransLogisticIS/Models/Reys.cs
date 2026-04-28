using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class Reys
    {
        public int IdReisa { get; set; }
        public int? IdMarshruta { get; set; }
        public DateTime DataOtpravki { get; set; }
        public DateTime? DataVozvrashcheniya { get; set; }
        public int? IdTransportnogoSredstva { get; set; }
        public int? IdSposobaOplaty { get; set; }

        public virtual Marshrut IdMarshrutaNavigation { get; set; }
        public virtual SposobOplaty IdSposobaOplatyNavigation { get; set; }
        public virtual TransportnoeSredstvo IdTransportnogoSredstvaNavigation { get; set; }
    }
}

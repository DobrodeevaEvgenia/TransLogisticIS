using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class TipPricepa
    {
        public TipPricepa()
        {
            TransportnoeSredstvo = new HashSet<TransportnoeSredstvo>();
        }

        public int IdTipaPricepa { get; set; }
        public string Naimenovanie { get; set; }

        public virtual ICollection<TransportnoeSredstvo> TransportnoeSredstvo { get; set; }
    }
}

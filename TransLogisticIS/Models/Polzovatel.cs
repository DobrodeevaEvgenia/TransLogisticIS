using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class Polzovatel
    {
        public Polzovatel()
        {
            TransportnoeSredstvo = new HashSet<TransportnoeSredstvo>();
            VoditelskoeUdostoverenie = new HashSet<VoditelskoeUdostoverenie>();
        }

        public int IdPolzovatelya { get; set; }
        public string Familiya { get; set; }
        public string Imya { get; set; }
        public string Otchestvo { get; set; }
        public DateTime? DataRozhdeniya { get; set; }
        public string KontaktnyyTelefon { get; set; }
        public string Email { get; set; }
        public int? IdTipaPolzovatelya { get; set; }
        public int? IdAvtorizacii { get; set; }

        public virtual Avtorizatsiya IdAvtorizaciiNavigation { get; set; }
        public virtual TipPolzovatelya IdTipaPolzovatelyaNavigation { get; set; }
        public virtual ICollection<TransportnoeSredstvo> TransportnoeSredstvo { get; set; }
        public virtual ICollection<VoditelskoeUdostoverenie> VoditelskoeUdostoverenie { get; set; }
    }
}

using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace TransLogisticIS.Models
{
    public partial class VoditelskoeUdostoverenie
    {
        public int IdVoditelskogoUdostovereniya { get; set; }
        public int IdPolzovatelya { get; set; }
        public string SeriyaINomer { get; set; }
        public DateTime DataVydachi { get; set; }
        public DateTime DataOkonchaniyaSroka { get; set; }
        public string Kategoriya { get; set; }
        public string Status { get; set; }

        public virtual Polzovatel IdPolzovatelyaNavigation { get; set; }
    }
}

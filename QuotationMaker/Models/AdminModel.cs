using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuotationMaker.Models
{
    public class RequestorList
    {
        public string requestor { get; set; }
        public string dept { get; set; }
        public int localnum { get; set; }
    }

    public class ItemList
    {
        public string item { get; set; }
        public decimal rate { get; set; }
    }

    public class LaborList
    {
        public string labor { get; set; }
        public decimal rate { get; set; }
    }
}

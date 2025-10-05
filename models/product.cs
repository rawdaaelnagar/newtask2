using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace newtask2.models
{
    internal class product
    {
        public int id { get; set; }
        public string name { get; set; }
        public int quantity { get; set; }
        public List<sale> Sales { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace newtask2
{
    internal class customer
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string creditcard { get; set; }

        public List<sale> Sales { get; set; }

    }
}

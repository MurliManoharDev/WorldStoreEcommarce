using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldStore.DataAccess.Models
{
    public class Customer : BaseClass
    {
        public string Name { get; set; }
        public int Phone { get; set; }
        public string Address { get; set; }
    }
}

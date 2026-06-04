using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeSystem
{
    internal class Models
    {
    }

    public class MenuItem
    {
        public int Id { get; set; }
        public string Category { get; set; } 
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public bool Available => Quantity > 0;
    }

    
}

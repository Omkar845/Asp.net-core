using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos
{
    public class ProductUpdateDto
    {
        public string Name { get; set; }
        public string SKU { get; set; }
        public string Description { get; set; }
        public int QuantityInStock { get; set; }
        public decimal Price { get; set; }
        //public byte[] RowVersion { get; set; }
    }
}

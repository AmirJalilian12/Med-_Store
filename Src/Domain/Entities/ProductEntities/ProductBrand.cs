using Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductEntities
{
    public class ProductBrand : BaseAuditableEntity , ICommands
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Summary { get; set; }
        public bool IsActive { get; set; }
        public bool IsDelete { get; set; }
    }
}

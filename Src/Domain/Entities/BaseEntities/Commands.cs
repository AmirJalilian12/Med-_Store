using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.BaseEntities
{
    public interface ICommands
    {
        public string Description { get; set; }
        public string Summary { get; set; }
        public bool IsActive { get; set; }
    }
    public class Commands : ICommands
    {
        public string Description { get; set; }
        public string Summary { get; set; }
        public bool IsActive { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BestWPF.API.Models
{
    public partial class Tech
    {
        public int TechId { get; set; }

        public string ClimateTechModel { get; set; }

        public int TechTypeId { get; set; }

    }

    public partial class CreateTech
    {
        public string ClimateTechModel { get; set; }

        public int TechTypeId { get; set; }
    }
}

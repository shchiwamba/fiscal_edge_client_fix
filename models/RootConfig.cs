using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTAVSDC.models
{
    public class RootConfig
    {
        public List<PosConfig> PosConfigs { get; set; }
        public AppConfig AppConfigs { get; set; }
    }
}

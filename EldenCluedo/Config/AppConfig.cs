using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EldenCluedo.Services;

namespace EldenCluedo.Config;

public class AppConfig
{

    // Base DLC
    public int? LastUsedSeedBaseDlc { get; set; }
    public int? LastRandomizedSeedBaseDlc { get; set; }
}


using System;

namespace AutoService22.Models
{
    [Flags]
    public enum WorkCapabilities
    {
        None = 0,
        EngineRepair = 1,
        TransmissionRepair = 2,
        BrakeSystem = 4,
        Electrical = 8,
        BodyWork = 16
    }
}
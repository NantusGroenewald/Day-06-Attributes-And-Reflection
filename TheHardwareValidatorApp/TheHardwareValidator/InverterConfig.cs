public class InverterConfig
{
    [ValidRange(220, 240)]
    public int GridVoltage { get; set; }

    [ValidRange(5, 20)]
    public int BatteryCapacityKwh { get; set; }
}

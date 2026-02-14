Console.WriteLine("--- Day 6: Reflection Validator ---");

var myConfig = new InverterConfig
{
    GridVoltage = 250,
    BatteryCapacityKwh = 10
};

List<string> errors = ConfigurationValidator.Validate(myConfig);

if (errors.Count > 0)
{
    Console.WriteLine("Validation Failed:");
    foreach (var error in errors) Console.WriteLine($"- {error}");
}
else
{
    Console.WriteLine("✅ Configuration is valid!");
}

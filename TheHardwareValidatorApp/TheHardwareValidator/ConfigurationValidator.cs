using System.Reflection;

public static class ConfigurationValidator
{
    public static List<string> Validate<T>(T item)
    {
        var errorList = new List<string>();

        Type type = typeof(T);

        PropertyInfo[] properties = type.GetProperties();

        foreach (PropertyInfo prop in properties)
        {
            var attribute = prop.GetCustomAttribute<ValidRangeAttribute>();
            if (attribute != null)
            {
                var value = (int)prop.GetValue(item);
                var min = attribute.Min;
                var max = attribute.Max;

                if (value < min || value > max)
                {
                    errorList.Add($"{prop.Name} value {value} is out of range ({min}-{max}).");
                }
            }
        }

        return errorList;
    }
}
using System.Globalization;
using System.Reflection;

namespace FlightReservationSystem.Presentation.Menus;
         //we do not create an object, call directly
internal static class ConsoleHelpers
{
    public static void Header(string title)
    {
        Console.Clear();
        Console.WriteLine(new string('=', 54));
        Console.WriteLine($" {title.ToUpperInvariant()}");
        Console.WriteLine(new string('=', 54));
    }
    public static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("This value is required.");
        }
    }

    public static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (int.TryParse(Console.ReadLine(), out var value))
                return value;

            Console.WriteLine("Please enter a valid integer.");
        }
    }

    public static decimal ReadDecimal(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out var value))
                return value;

            Console.WriteLine("Please enter a valid number (example: 125.50).");
        }
    }

    public static DateTime ReadDateTime(string label)
    {
        while (true)
        {
            Console.Write($"{label} (yyyy-MM-dd HH:mm): ");
            if (DateTime.TryParseExact(Console.ReadLine(),
                    new[] { "yyyy-MM-dd HH:mm", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
                return value;

            Console.WriteLine("Invalid date. Example: 2026-12-31 14:30");
        }
    }

    public static TEnum ReadEnum<TEnum>(string label) where TEnum : struct, Enum
    {
        while (true)
        {
            Console.WriteLine($"{label} options: {string.Join(", ", Enum.GetNames<TEnum>())}");
            Console.Write($"{label}: ");
            if (Enum.TryParse<TEnum>(Console.ReadLine(), true, out var value) &&
                Enum.IsDefined(value))
                return value;

            Console.WriteLine("Please enter one of the listed values.");
        }
    }

    public static bool Confirm(string message)
    {
        Console.Write($"{message} (y/n): ");
        return string.Equals(Console.ReadLine()?.Trim(), "y",
            StringComparison.OrdinalIgnoreCase);
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }

    public static void Print(object? value)
    {
        if (value is null)
        {
            Console.WriteLine("No result found.");
            return;
        }

        if (value is string text)
        {
            Console.WriteLine(text);
            return;
        }

        if (value is System.Collections.IEnumerable items)
        {
            var any = false;
            foreach (var item in items)
            {
                any = true;
                PrintObject(item);
                Console.WriteLine(new string('-', 40));
            }

            if (!any)
                Console.WriteLine("No records found.");

            return;
        }

        PrintObject(value);
    }

    private static void PrintObject(object? item)
    {
        if (item is null)
        {
            Console.WriteLine("(null)");
            return;
        }

        var properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && IsSimple(p.PropertyType));

        foreach (var property in properties)
        {
            object? value;
            try { value = property.GetValue(item); }
            catch { continue; }

            Console.WriteLine($"{property.Name}: {value ?? "(null)"}");
        }
    }

    private static bool IsSimple(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type.IsPrimitive || type.IsEnum || type == typeof(string) ||
               type == typeof(decimal) || type == typeof(DateTime) ||
               type == typeof(Guid);
    }

    public static TDto ReadDto<TDto>(string title, params string[] skipProperties)
        where TDto : new()
    {
        Header(title);
        var dto = new TDto();
        var skipped = new HashSet<string>(skipProperties, StringComparer.OrdinalIgnoreCase);

        foreach (var property in typeof(TDto).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!property.CanWrite || skipped.Contains(property.Name))
                continue;

            var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            if (!IsSimple(type))
                continue;

            while (true)
            {
                Console.Write($"{property.Name}{(Nullable.GetUnderlyingType(property.PropertyType) != null ? " (optional)" : "")}: ");
                var input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input) && Nullable.GetUnderlyingType(property.PropertyType) != null)
                {
                    property.SetValue(dto, null);
                    break;
                }

                try
                {
                    object converted;
                    if (type == typeof(string))
                        converted = input ?? "";
                    else if (type == typeof(int))
                        converted = int.Parse(input!);
                    else if (type == typeof(decimal))
                        converted = decimal.Parse(input!, CultureInfo.InvariantCulture);
                    else if (type == typeof(DateTime))
                        converted = DateTime.Parse(input!, CultureInfo.InvariantCulture);
                    else if (type == typeof(bool))
                        converted = bool.Parse(input!);
                    else if (type.IsEnum)
                        converted = Enum.Parse(type, input!, true);
                    else
                        converted = Convert.ChangeType(input, type, CultureInfo.InvariantCulture)!;

                    property.SetValue(dto, converted);
                    break;
                }
                catch
                {
                    Console.WriteLine("Invalid value. Try again.");
                }
            }
        }

        return dto;
    }
}

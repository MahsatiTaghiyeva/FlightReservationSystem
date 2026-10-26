namespace FlightReservationSystem.Presentation.Menus;

/// <summary>Shared helpers used by every menu class.</summary>
public abstract class MenuBase
{
    // The LAST option is always shown as "0".
    protected static void MenuOptions(params string[] options)
    {
        for (var i = 0; i < options.Length - 1; i++)
            Console.WriteLine($"{i + 1}. {options[i]}");
        Console.WriteLine("0. " + options[^1]);
    }

    protected static int ReadPositiveInt(string label)
    {
        while (true)
        {
            var value = ConsoleHelpers.ReadInt(label);
            if (value > 0) return value;
            Console.WriteLine("Enter a number greater than zero.");
        }
    }

    protected static void InvalidChoice() =>
        Console.WriteLine("Invalid choice. Please try again.");
}
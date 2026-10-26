using FlightReservationSystem.Business.DTOs.FlightPriceRuleDto;
using FlightReservationSystem.Business.Services.Interfaces;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class FlightPriceRuleMenu : MenuBase
{
    private readonly IFlightPriceRuleService _priceRule;

    public FlightPriceRuleMenu(IFlightPriceRuleService priceRule)
    {
        _priceRule = priceRule;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Flight Price Rule Management");
            MenuOptions("Add price rule", "Update price rule", "Remove price rule", "List price rules", "Rules by flight", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1": ConsoleHelpers.Print(await _priceRule.AddFlightPriceRuleAsync(ConsoleHelpers.ReadDto<CreateFlightPriceRuleDto>("Add Price Rule"))); break;
                case "2": ConsoleHelpers.Print(await _priceRule.UpdateFlightPriceRuleAsync(ConsoleHelpers.ReadInt("Rule ID"), ConsoleHelpers.ReadDto<UpdateFlightPriceRuleDto>("Update Price Rule"))); break;
                case "3":
                    if (ConsoleHelpers.Confirm("Remove this price rule?")) { await _priceRule.RemoveFlightPriceRuleAsync(ConsoleHelpers.ReadInt("Rule ID")); Console.WriteLine("Price rule removed."); }
                    break;
                case "4": ConsoleHelpers.Print(await _priceRule.GetAllFlightPriceRulesAsync()); break;
                case "5": ConsoleHelpers.Print(await _priceRule.GetFlightPriceRulesByFlightIdAsync(ConsoleHelpers.ReadInt("Flight ID"))); break;
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }
}
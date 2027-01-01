using Radzen;
using UIPooc.Models;
using UIPooc.Services;

namespace UIPooc.Components.Dialogs;

internal static class FlagNotificationHandler
{
    public static async Task<bool> ShowFlagNotification(DialogService dialogService, 
                                                        IModelService modelService, 
                                                        Holding holding, 
                                                        Equity? equity, 
                                                        Flags flag, 
                                                        bool isMinimum)
    {
        var parameters = new Dictionary<string, object>
        {
            { nameof(FlagNotificationDialog.HoldingName), holding.Name },
            { nameof(FlagNotificationDialog.FlaggedValue), equity?.CurrentMarketPrice ?? holding.Index },
            { nameof(FlagNotificationDialog.FlagMin), (decimal)flag.FlagMin },
            { nameof(FlagNotificationDialog.FlagMax), (decimal)flag.FlagMax },
            { nameof(FlagNotificationDialog.IsMinimum), isMinimum },
            { nameof(FlagNotificationDialog.Date), DateOnly.FromDateTime(DateTime.Today) },
            { nameof(FlagNotificationDialog.RemainingReminderDays), flag.ReminderDays }
        };

        if (equity != null)
            parameters.Add(nameof(FlagNotificationDialog.EquityName), equity.Symbol);

        var result = await dialogService.OpenAsync<FlagNotificationDialog>(
            equity == null ? "Holding Flag Notification" : "Equity Flag Notification",
            parameters!,
            new DialogOptions { Width = "500px", Height = "auto", Resizable = true, Draggable = true });

        if (result is not ValueTuple<string, decimal, decimal> values)
            throw new InvalidOperationException("Invalid flag notification result.");

        var flagMin = (float)values.Item2;
        var flagMax = (float)values.Item3;
        var today = DateOnly.FromDateTime(DateTime.Today);
        var isNewReminder = flag.FlagDate != today;
        var settingsChanged = flag.FlagMin != flagMin || flag.FlagMax != flagMax;

        if (!isNewReminder && !settingsChanged)
            return false;

        if (isNewReminder)
        {
            flag.ReminderDays--;
            flag.FlagMessage = values.Item1;
        }

        if (settingsChanged)
        {
            flag.FlagMin = flagMin;
            flag.FlagMax = flagMax;
            flag.ReminderDays = flag.MaxReminderDays;
            flag.FlagMessage = $"Flag settings changed: Min={flagMin}, Max={flagMax}";
        }

        flag.FlagDate = today;
        await modelService.UpsertFlag(flag);
        return true;
    }
}

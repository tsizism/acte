using Microsoft.AspNetCore.Components;
using Radzen;
using UIPooc.Models;
using UIPooc.Services;
using UIPooc.Components.Dialogs;

namespace UIPooc.Components.Pages;

public partial class HoldingsIndex
{
    [Inject]
    private IModelService ModelService { get; set; } = default!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    [Inject]
    private NotificationService NotificationService { get; set; } = default!;

    [Inject]
    private DialogService DialogService { get; set; } = default!;

    private List<Holding> _holdings = [];
    private Dictionary<int, Flags> _holdingFlags = [];
    private IList<Holding>? _selectedHoldings;
    private bool _isLoading;
    private int _totalEquities;
    private decimal _averageIndex;
    private string _renameInput = string.Empty;
    protected readonly Queue<(Holding Holding, Flags Flag, bool IsMinimum)> _pendingFlagNotifications = new();
    protected bool _showingFlagNotifications;

    protected override async Task OnInitializedAsync()
    {
        await LoadHoldingsAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_showingFlagNotifications || _pendingFlagNotifications.Count == 0)
            return;

        _showingFlagNotifications = true;
        try
        {
            while (_pendingFlagNotifications.TryDequeue(out var notification))
            {
                var parameters = new Dictionary<string, object>
                {
                    { nameof(FlagNotificationDialog.HoldingName), notification.Holding.Name },
                    { nameof(FlagNotificationDialog.FlaggedValue), notification.Holding.Index },
                    { nameof(FlagNotificationDialog.FlagMin), (decimal)notification.Flag.FlagMin },
                    { nameof(FlagNotificationDialog.FlagMax), (decimal)notification.Flag.FlagMax },
                    { nameof(FlagNotificationDialog.IsMinimum), notification.IsMinimum },
                    { nameof(FlagNotificationDialog.Date), DateOnly.FromDateTime(DateTime.Today) },
                    { nameof(FlagNotificationDialog.RemainingReminderDays), notification.Flag.ReminderDays }
                };

                var result = await DialogService.OpenAsync<FlagNotificationDialog>(
                    "Holding Flag Notification",
                    parameters,
                    new DialogOptions { Width = "500px", Height = "auto", Resizable = true, Draggable = true });

                if (result is not ValueTuple<string, decimal, decimal> values)
                    throw new InvalidOperationException("Invalid flag notification result.");

                var flagMin = (float)values.Item2;
                var flagMax = (float)values.Item3;
                var today = DateOnly.FromDateTime(DateTime.Today);
                var isNewReminder = notification.Flag.FlagDate != today;
                var settingsChanged = notification.Flag.FlagMin != flagMin || notification.Flag.FlagMax != flagMax;
                if (isNewReminder || settingsChanged)
                {
                    if (isNewReminder)
                    {
                        notification.Flag.ReminderDays--;
                        notification.Flag.FlagMessage = values.Item1;
                    }

                    if (settingsChanged)
                    {
                        notification.Flag.FlagMin = flagMin;
                        notification.Flag.FlagMax = flagMax;
                        notification.Flag.ReminderDays = notification.Flag.MaxReminderDays;
                        notification.Flag.FlagMessage = $"Flag settings changed: Min={flagMin}, Max={flagMax}";
                    }

                    notification.Flag.FlagDate = today;
                    await ModelService.UpsertFlag(notification.Flag);
                    StateHasChanged();
                }
            }
        }
        catch (Exception ex)
        {
            _pendingFlagNotifications.Clear();
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = $"Failed to display or update holding flag notifications: {ex.Message}",
                Duration = 4000
            });
        }
        finally
        {
            _showingFlagNotifications = false;
        }
    }

    private async Task LoadHoldingsAsync()
    {
        //if (_loaded) return;

        _isLoading = true;
        try
        {
            _holdings = await ModelService.GetAllHoldingsAsync();

            _holdingFlags = (await ModelService.GetAllHoldingsFlagsAsync())
                .GroupBy(f => f.EntityId)
                .ToDictionary(g => g.Key, g => g.First());

            CalculateSummary();

            _pendingFlagNotifications.Clear();
            foreach (var holding in _holdings)
            {
                if (GetHoldingFlag(holding.HoldingId) is not { FlagOn: true, IsDeleted: false } flag)
                {
                    continue;
                }

                if (flag.ReminderDays <= 0)
                {
                    continue;
                }

                bool resetReminderDays = flag.ReminderDays < flag.MaxReminderDays;
                if (flag.FlagMin != 0 && holding.Index <= (decimal)flag.FlagMin)
                {
                    _pendingFlagNotifications.Enqueue((holding, flag, true));
                    resetReminderDays = false;
                }

                if (flag.FlagMax != 0 && holding.Index >= (decimal)flag.FlagMax)
                {
                    _pendingFlagNotifications.Enqueue((holding, flag, false));
                    resetReminderDays = false;
                }

                if (resetReminderDays)
                {
                    flag.ReminderDays = flag.MaxReminderDays;
                    await ModelService.UpsertFlag(flag);
                }
            }
        }
        catch (InvalidOperationException ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "InvalidOperationException",
                Detail = $"Failed to load holdings: {ex.Message}",
                Duration = 2000,
                CloseOnClick = true
            });
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = $"Failed to load holdings: {ex.Message}",
                Duration = 4000
            });
        }
        finally
        {
            _isLoading = false;
            _loaded = true;
        }
    }

    private Flags? GetHoldingFlag(int holdingId) =>
        _holdingFlags.TryGetValue(holdingId, out Flags? flag) ? flag : null;

    private void CalculateSummary()
    {
        _totalEquities = _holdings.Sum(h => h.Equities.Count);
        _averageIndex = _holdings.Count > 0 ? _holdings.Average(h => h.Index) : 0;
    }

    private void ViewEquities(int holdingId)
    {
        var holding = _holdings.FirstOrDefault(h => h.HoldingId == holdingId);
        var route = holding?.Type == HoldingType.WatchList ? "watchlist-equities" : "equities";
        NavigationManager.NavigateTo($"/{route}/{holdingId}");
    }

    private void ViewTransactions(int holdingId)
    {
        NavigationManager.NavigateTo($"/holdings/{holdingId}/transactions");
    }

    private void ViewHoldingHistory(int holdingId)
    {
        NavigationManager.NavigateTo($"/holdings/{holdingId}/history");
    }

    private void CreateNewHolding()
    {
        NavigationManager.NavigateTo("/holdings/create");
    }

    private async Task CloneHolding(Holding holding)
    {
        try
        {
            var clonedHoldingName = $"{holding.Name}-Copy";
            var counter = 1;

            // Check if name already exists and increment counter
            while (_holdings.Any(h => h.Name == clonedHoldingName))
            {
                counter++;
                clonedHoldingName = $"{holding.Name} - Copy ({counter})";
            }

            var clonedHolding = await ModelService.CloneHoldingAsync(holding.HoldingId, clonedHoldingName, cloneEquities: true);

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Success",
                Detail = $"Holding '{holding.Name}' cloned as '{clonedHoldingName}' with {clonedHolding.Equities.Count} equities.",
                Duration = 4000
            });

            await LoadHoldingsAsync();
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = $"Failed to clone holding: {ex.Message}",
                Duration = 4000
            });
        }
    }

    private async Task RenameHolding(Holding holding)
    {
        _renameInput = holding.Name;

        var parameters = new Dictionary<string, object>
        {
            { "HoldingName", holding.Name }
        };

        var result = await DialogService.OpenAsync<RenameHoldingDialog>(
            "Rename Holding", 
            parameters!, 
            new DialogOptions { Width = "400px", Resizable = false, Draggable = false });

        if (result == null)
        {
            return; // User cancelled
        }

        string newName = result.ToString().Trim();

        if (string.IsNullOrWhiteSpace(newName))
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Warning,
                Summary = "Warning",
                Detail = "Holding name cannot be empty.",
                Duration = 4000
            });
            return;
        }

        // Check if name already exists
        if (_holdings.Any(h => h.Name.Equals(newName, StringComparison.OrdinalIgnoreCase) && h.HoldingId != holding.HoldingId))
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Warning,
                Summary = "Warning",
                Detail = $"A holding with the name '{newName}' already exists.",
                Duration = 4000
            });
            return;
        }

        try
        {
            var originalHolding = _holdings.First(h => h.HoldingId == holding.HoldingId);
            var oldName = originalHolding.Name;
            originalHolding.Name = newName;
            await ModelService.UpdateHoldingAsync(originalHolding);

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Success",
                Detail = $"Holding renamed from '{oldName}' to '{newName}'.",
                Duration = 4000
            });

            await LoadHoldingsAsync();
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = $"Failed to rename holding: {ex.Message}",
                Duration = 4000
            });
        }
    }

    private static BadgeStyle GetHoldingTypeBadgeStyle(HoldingType type) => type switch
    {
        HoldingType.Active => BadgeStyle.Success,
        HoldingType.WatchList => BadgeStyle.Info,
        HoldingType.SoldAndKeep => BadgeStyle.Warning,
        HoldingType.Waitlist => BadgeStyle.Primary,
        HoldingType.Blacklist => BadgeStyle.Danger,
        _ => BadgeStyle.Light
    };

    private async Task OpenHoldingFlagSettingsDialog(Holding holding)
    {
        if (holding == null)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = "Holding is null. Cannot open flag settings dialog.",
                Duration = 4000
            });
            return;
        }

        Flags? flag = GetHoldingFlag(holding.HoldingId);

        var parameters = new Dictionary<string, object?>
        {
            { "FlagMinValue", flag != null ? (decimal?)flag.FlagMin : null },
            { "FlagMaxValue", flag != null ? (decimal?)flag.FlagMax : null }
        };

        var result = await DialogService.OpenAsync<FlagSettingsDialog>(
            $"Flag Settings - {holding.Name}",
            parameters!,
            new DialogOptions { Width = "500px", Height = "auto", Resizable = true, Draggable = true });

        if (result is not ValueTuple<decimal?, decimal?> && result == null)
        {
            return; // User cancelled the dialog
        }

        if (result is not ValueTuple<decimal?, decimal?> tuple)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Warning,
                Summary = "Warning",
                Detail = "Invalid flag settings returned from dialog.",
                Duration = 4000
            });
            return;
        }

        if (flag == null)
        {
            flag = Flags.CreateDefault(0, holding.HoldingId, FlagEntityType.Holding);
        }

        flag.FlagOn = tuple.Item1.HasValue || tuple.Item2.HasValue;
        flag.FlagMin = (float)(tuple.Item1 ?? 0);
        flag.FlagMax = (float)(tuple.Item2 ?? 0);

        var confirmed = await DialogService.Confirm(
                $"Save flag settings for '{holding.Name}'?\n\n" +
                $"FlagId: {flag.FlagId}\n" +
                $"ParentId: {flag.ParentId}\n" +
                $"EntityId: {flag.EntityId}\n" +
                $"EntityType: {flag .EntityType}\n" +
                $"FlagOn: {tuple.Item1.HasValue || tuple.Item2.HasValue}\n" +
                $"FlagDate: {flag.FlagDate:yyyy-MM-dd}\n" +
                $"FlagMax: {(float)(tuple.Item2 ?? 0):N2}\n" +
                $"FlagMin: {(float)(tuple.Item1 ?? 0):N2}\n" +
                $"DayPercentageThreshold: {flag.DayPercentageThreshold}\n" +
                $"AllTimeHighLow: {flag.AllTimeHighLow}\n" +
                $"MaxReminderDays: {flag.MaxReminderDays}\n" +
                $"ReminderDays: {flag.ReminderDays}\n" +
                $"FlagMessage: {flag.FlagMessage}\n" +
                $"IsDeleted: {flag.IsDeleted}",
                "Confirm Flag Settings",
                new ConfirmOptions
                {
                    OkButtonText = "Save",
                    CancelButtonText = "Cancel",
                    Width = "400px",
                    Style = "white-space: pre-line;"
                });

        if (confirmed != true)
        {
            return;
        }
        await SaveHoldingFlagSettings(holding, flag!, tuple.Item1, tuple.Item2);
    }

    private async Task SaveHoldingFlagSettings(Holding holding, Flags flag, decimal? flagMin, decimal? flagMax)
    {
        try
        {
            flag.FlagOn = flagMin.HasValue || flagMax.HasValue;
            flag.FlagMin = (float)(flagMin ?? 0);
            flag.FlagMax = (float)(flagMax ?? 0);

            var saved = await ModelService.UpsertFlag(flag);
            _holdingFlags[holding.HoldingId] = saved;

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Success",
                Detail = $"Flag settings updated for '{holding.Name}': Min = {flagMin?.ToString("N2") ?? "N/A"}, Max = {flagMax?.ToString("N2") ?? "N/A"}",
                Duration = 3000
            });
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = $"Failed to update flag settings: {ex.Message}",
                Duration = 4000
            });
        }
    }

    private async Task DeleteHoldingAsync(Holding holding)
    {
        var confirmed = await DialogService.Confirm(
            $"Delete holding '{holding.Name}' and its {holding.Equities.Count} equities? This action cannot be undone.",
            "Delete Holding",
            new ConfirmOptions
            {
                OkButtonText = "Delete",
                CancelButtonText = "Cancel",
                Width = "400px"
            });

        if (confirmed != true)
        {
            return;
        }

        try
        {
            await ModelService.DeleteHoldingAsync(holding.HoldingId);

            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Success,
                Summary = "Success",
                Detail = $"Holding '{holding.Name}' deleted.",
                Duration = 4000
            });

            await LoadHoldingsAsync();
        }
        catch (Exception ex)
        {
            NotificationService.Notify(new NotificationMessage
            {
                Severity = NotificationSeverity.Error,
                Summary = "Error",
                Detail = $"Failed to delete holding: {ex.Message}",
                Duration = 4000
            });
        }
    }

}

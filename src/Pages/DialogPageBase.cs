using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;

namespace BlazorTauri.Pages;

public abstract class DialogPageBase : ComponentBase
{
    [Inject] protected DialogService dialogService { get; set; } = default!;
    [Inject] protected NotificationService notificationService { get; set; } = default!;

    protected string? errorMessage;
    protected bool errorVisible = false;

    protected async Task CancelButtonClick(MouseEventArgs args)
    {
        dialogService.Close(null);
    }

    protected async Task<List<string>> LoadList(Func<Task<(List<string>? Data, string? Error)>> fetch)
    {
        var (data, error) = await fetch();
        if (error is not null)
            notificationService.Notify(NotificationSeverity.Error, "Hiba", error, duration: 5000);
        return data ?? [];
    }
}
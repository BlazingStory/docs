using System.Reflection;
using Microsoft.JSInterop;

namespace BlazingStory.Docs.Services;

/// <summary>
/// Keeps the choice of the visitor about Microsoft Clarity, which "js/clarity-consent.js" loads only after the visitor allowed it.
/// </summary>
public sealed class AnalyticsConsentService(IJSRuntime jsRuntime) : IAsyncDisposable
{
    // The build writes the ID into the assembly from the CLARITY_PROJECT_ID environment variable (see the csproj). It is not a secret. No ID turns the whole feature off.
    private static string ProjectId { get; } = ReadProjectId();

    // The ID ends up in a script URL, so anything but the lowercase letters and digits of a real project ID is dropped.
    private static string ReadProjectId()
    {
        var projectId = typeof(AnalyticsConsentService).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "ClarityProjectId")?.Value?.Trim() ?? "";
        return projectId.All(character => character is (>= 'a' and <= 'z') or (>= '0' and <= '9')) ? projectId : "";
    }

    /// <summary>Whether this site uses Clarity at all.</summary>
    public static bool IsEnabled => ProjectId.Length > 0;

    /// <summary>The choice of the visitor, or null when there is none yet.</summary>
    public bool? IsAllowed { get; private set; }

    /// <summary>Whether the visitor still has to be asked. Stays false until the stored choice has been read.</summary>
    public bool NeedsChoice { get; private set; }

    /// <summary>Occurs when the choice was read or changed.</summary>
    public event Action? Changed;

    private IJSObjectReference? _jsModule;

    private async ValueTask<IJSObjectReference> GetJsModuleAsync() => this._jsModule ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/clarity-consent.js");

    /// <summary>Reads the stored choice, and starts Clarity if the visitor allowed it before.</summary>
    public async Task InitializeAsync()
    {
        if (!IsEnabled) return;

        try
        {
            var module = await this.GetJsModuleAsync();
            this.Update(await module.InvokeAsync<bool?>("initialize", ProjectId));
        }
        catch (JSException)
        {
            // A content blocker or a disabled local storage ends up here. Without a stored choice, Clarity just stays off.
        }
    }

    /// <summary>Stores the choice of the visitor and applies it. Taking back a permission reloads the page.</summary>
    /// <param name="allowed">Whether the visitor allows Clarity.</param>
    public async Task SetAsync(bool allowed)
    {
        try
        {
            var module = await this.GetJsModuleAsync();
            await module.InvokeVoidAsync("setConsent", ProjectId, allowed);
            this.Update(allowed);
        }
        catch (JSException)
        {
            // The choice could not be stored, so it stays as it was. See "InitializeAsync".
        }
    }

    private void Update(bool? isAllowed)
    {
        this.IsAllowed = isAllowed;
        this.NeedsChoice = isAllowed is null;
        this.Changed?.Invoke();
    }

    /// <summary>Releases the JavaScript module reference used by this service.</summary>
    public async ValueTask DisposeAsync()
    {
        if (this._jsModule is not null)
        {
            try { await this._jsModule.DisposeAsync(); }
            catch (JSDisconnectedException) { } // Ignore if the JS runtime is already disconnected
            this._jsModule = null;
        }
    }
}

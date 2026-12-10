// <copyright file="DashboardWidgetBase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// The behavior shared by the built-in widgets: validation of the settings against the options and resolution of the
/// settings with the defaults.
/// </summary>
public abstract class DashboardWidgetBase : IDashboardWidget
{
    /// <inheritdoc/>
    public abstract string Id { get; }

    /// <inheritdoc/>
    public abstract string Title { get; }

    /// <inheritdoc/>
    public abstract string Description { get; }

    /// <inheritdoc/>
    public abstract string Type { get; }

    /// <inheritdoc/>
    public abstract int DefaultWidth { get; }

    /// <inheritdoc/>
    public abstract int DefaultHeight { get; }

    /// <inheritdoc/>
    public virtual IReadOnlyList<WidgetOption> Options => [];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, string> ValidateSettings(IReadOnlyDictionary<string, JsonElement> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var errors = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (name, value) in settings)
        {
            var option = Options.FirstOrDefault(o => string.Equals(o.Name, name, StringComparison.Ordinal));
            if (option is null)
            {
                errors[name] = $"The option \"{name}\" is not available for this widget.";
            }
            else if (string.Equals(option.Type, WidgetOption.EnumType, StringComparison.Ordinal))
            {
                if (!IsAllowedValue(option, value))
                {
                    errors[name] = $"The option \"{name}\" must be one of: {string.Join(", ", option.Values)}.";
                }
            }
            else if (!IsInRange(option, value))
            {
                errors[name] = $"The option \"{name}\" must be an integer between {option.Min.ToString(CultureInfo.InvariantCulture)} and {option.Max.ToString(CultureInfo.InvariantCulture)}.";
            }
        }

        return errors;
    }

    /// <inheritdoc/>
    public abstract Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken);

    /// <summary>Completes the given settings with the defaults; unknown and invalid values are dropped.</summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The effective value of every option: a string or an integer.</returns>
    protected IReadOnlyDictionary<string, object> Resolve(IReadOnlyDictionary<string, JsonElement> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var resolved = new Dictionary<string, object>(StringComparer.Ordinal);
        foreach (var option in Options)
        {
            resolved[option.Name] = settings.TryGetValue(option.Name, out var value) ? ResolveValue(option, value) : option.Default;
        }

        return resolved;
    }

    private static object ResolveValue(WidgetOption option, JsonElement value) =>
        string.Equals(option.Type, WidgetOption.EnumType, StringComparison.Ordinal)
            ? ResolveEnum(option, value)
            : ResolveInteger(option, value);

    private static object ResolveEnum(WidgetOption option, JsonElement value) =>
        IsAllowedValue(option, value) ? value.GetString()! : option.Default;

    private static object ResolveInteger(WidgetOption option, JsonElement value) =>
        IsInRange(option, value) ? value.GetInt32() : option.Default;

    private static bool IsAllowedValue(WidgetOption option, JsonElement value) =>
        value.ValueKind == JsonValueKind.String && option.Values.Contains(value.GetString(), StringComparer.Ordinal);

    private static bool IsInRange(WidgetOption option, JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) && number >= option.Min && number <= option.Max;
}

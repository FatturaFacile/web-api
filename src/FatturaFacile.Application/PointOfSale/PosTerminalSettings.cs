// <copyright file="PosTerminalSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The effective configuration of a terminal, always completed with the defaults so the clients never see a missing key.</summary>
/// <param name="Shortcuts">The keyboard shortcuts by action.</param>
/// <param name="ReceiptLayout">The receipt layout document.</param>
/// <param name="Rounding">The rounding rule.</param>
/// <param name="LoyaltyPointValue">The value of one loyalty point, as a decimal string with 4 places.</param>
/// <param name="CashDenominations">The notes and coins, as decimal strings with 2 places.</param>
public sealed record PosTerminalSettings(
    IReadOnlyDictionary<string, string> Shortcuts,
    JsonElement ReceiptLayout,
    PosRoundingInput Rounding,
    string LoyaltyPointValue,
    IReadOnlyList<string> CashDenominations)
{
    private static readonly JsonSerializerOptions Storage = new(JsonSerializerDefaults.Web);

    private static readonly JsonElement EmptyLayout = JsonSerializer.SerializeToElement(new Dictionary<string, string>(StringComparer.Ordinal));

    private static readonly decimal[] ItalianDenominations = [500m, 200m, 100m, 50m, 20m, 10m, 5m, 2m, 1m, 0.5m, 0.2m, 0.1m, 0.05m, 0.02m, 0.01m];

    private static readonly decimal[] SwissDenominations = [1000m, 200m, 100m, 50m, 20m, 10m, 5m, 2m, 1m, 0.5m, 0.2m, 0.1m, 0.05m];

    /// <summary>Serializes a settings document for storage.</summary>
    /// <param name="input">The document, or null.</param>
    /// <returns>The JSON, or null.</returns>
    public static string? Serialize(PosTerminalSettingsInput? input) => input is null ? null : JsonSerializer.Serialize(input, Storage);

    /// <summary>Builds the effective settings of a terminal.</summary>
    /// <param name="terminal">The terminal.</param>
    /// <returns>The settings.</returns>
    public static PosTerminalSettings Of(PosTerminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        var stored = terminal.SettingsJson is { Length: > 0 } json ? JsonSerializer.Deserialize<PosTerminalSettingsInput>(json, Storage) : null;
        var swiss = string.Equals(terminal.Jurisdiction, PosJurisdictions.Switzerland, StringComparison.Ordinal);
        var shortcuts = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["search"] = "F2",
            ["customer"] = "F4",
            ["park"] = "F8",
            ["split_payment"] = "F9",
            ["quick_cash"] = "F12",
            ["cancel"] = "Escape",
        };
        foreach (var shortcut in stored?.Shortcuts ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            shortcuts[shortcut.Key] = shortcut.Value;
        }

        var standard = swiss ? SwissDenominations : ItalianDenominations;
        var denominations = stored?.CashDenominations is { Count: > 0 } chosen ? chosen : standard;
        return new PosTerminalSettings(
            shortcuts,
            stored?.ReceiptLayout is { ValueKind: JsonValueKind.Object or JsonValueKind.Array } layout ? layout : EmptyLayout,
            new PosRoundingInput(stored?.Rounding?.Mode ?? (swiss ? "chf_005" : "none")),
            (stored?.LoyaltyPointValue ?? 0.01m).ToString("0.0000", CultureInfo.InvariantCulture),
            [.. denominations.Select(value => value.ToString("0.00", CultureInfo.InvariantCulture))]);
    }
}

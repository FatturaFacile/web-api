// <copyright file="StatementSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.AgentCommissions.Common;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The "fiscal_snapshot" of a statement: the fiscal figures of the settlement, the yearly balance before it and the user who drew
/// the statement up.
/// </summary>
public sealed class StatementSnapshot
{
    /// <summary>Gets the fiscal figures of the settlement.</summary>
    [JsonPropertyName("fiscal")]
    public required FiscalFiguresDto Fiscal { get; init; }

    /// <summary>Gets the yearly balance before the settlement.</summary>
    [JsonPropertyName("balance_before")]
    public required YearBalanceSnapshot BalanceBefore { get; init; }

    /// <summary>Gets the user who drew the statement up.</summary>
    [JsonPropertyName("actor")]
    public Guid? Actor { get; init; }

    /// <summary>Gets the rate stored in the fiscal figures of a snapshot.</summary>
    /// <param name="snapshot">The "fiscal_snapshot" of a statement.</param>
    /// <param name="name">The key of the rate, such as "vat_rate".</param>
    /// <returns>The rate as text with four decimals, or <see langword="null"/> when the snapshot holds none.</returns>
    public static string? FiscalRate(JsonElement? snapshot, string name)
    {
        string? text = null;
        if (snapshot is { ValueKind: JsonValueKind.Object } root
            && root.TryGetProperty("fiscal", out var fiscal)
            && YearBalanceSnapshot.Read(fiscal, name) is { } rate)
        {
            text = DecimalText.Format(rate, DecimalText.RateScale);
        }

        return text;
    }

    /// <summary>Converts the snapshot to the JSON value stored on the statement.</summary>
    /// <returns>The JSON value.</returns>
    public JsonElement ToJson() => JsonSerializer.SerializeToElement(this);
}

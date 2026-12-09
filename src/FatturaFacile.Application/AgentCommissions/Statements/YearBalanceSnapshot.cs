// <copyright file="YearBalanceSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The yearly figures of an agent as they were before a statement was drawn up ("balance_before" of the snapshot), so that voiding
/// the statement takes its effect back (Laravel "StatementService::balanceArray").
/// </summary>
public sealed class YearBalanceSnapshot
{
    /// <summary>Gets the commission settled so far in the year.</summary>
    [JsonPropertyName("commission_ytd")]
    public required string CommissionYtd { get; init; }

    /// <summary>Gets the Enasarco base so far in the year.</summary>
    [JsonPropertyName("enasarco_base_ytd")]
    public required string EnasarcoBaseYtd { get; init; }

    /// <summary>Gets the Enasarco contribution of the agent so far in the year.</summary>
    [JsonPropertyName("enasarco_agent_ytd")]
    public required string EnasarcoAgentYtd { get; init; }

    /// <summary>Gets the Enasarco contribution of the company so far in the year.</summary>
    [JsonPropertyName("enasarco_company_ytd")]
    public required string EnasarcoCompanyYtd { get; init; }

    /// <summary>Gets the FIRR so far in the year.</summary>
    [JsonPropertyName("firr_ytd")]
    public required string FirrYtd { get; init; }

    /// <summary>Gets the ceiling that was stored, or <see langword="null"/>.</summary>
    [JsonPropertyName("massimale")]
    public string? Massimale { get; init; }

    /// <summary>Gets the floor that was stored, or <see langword="null"/>.</summary>
    [JsonPropertyName("minimale")]
    public string? Minimale { get; init; }

    /// <summary>Captures the figures of a balance.</summary>
    /// <param name="balance">The balance.</param>
    /// <returns>The snapshot.</returns>
    public static YearBalanceSnapshot From(AgentYearBalance balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        return new YearBalanceSnapshot
        {
            CommissionYtd = Money(balance.CommissionYtd),
            EnasarcoBaseYtd = Money(balance.EnasarcoBaseYtd),
            EnasarcoAgentYtd = Money(balance.EnasarcoAgentYtd),
            EnasarcoCompanyYtd = Money(balance.EnasarcoCompanyYtd),
            FirrYtd = Money(balance.FirrYtd),
            Massimale = DecimalText.FormatOrNull(balance.Massimale, DecimalText.AmountScale),
            Minimale = DecimalText.FormatOrNull(balance.Minimale, DecimalText.AmountScale),
        };
    }

    /// <summary>Puts the figures of the stored "balance_before" back on a balance.</summary>
    /// <param name="snapshot">The "fiscal_snapshot" of a statement.</param>
    /// <param name="balance">The balance of the year.</param>
    /// <returns><see langword="true"/> when the snapshot holds the figures and the balance was restored.</returns>
    public static bool TryRestore(JsonElement? snapshot, AgentYearBalance balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        if (snapshot is not { ValueKind: JsonValueKind.Object } root
            || !root.TryGetProperty("balance_before", out var before)
            || before.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        balance.CommissionYtd = Read(before, "commission_ytd") ?? 0m;
        balance.EnasarcoBaseYtd = Read(before, "enasarco_base_ytd") ?? 0m;
        balance.EnasarcoAgentYtd = Read(before, "enasarco_agent_ytd") ?? 0m;
        balance.EnasarcoCompanyYtd = Read(before, "enasarco_company_ytd") ?? 0m;
        balance.FirrYtd = Read(before, "firr_ytd") ?? 0m;
        balance.Massimale = Read(before, "massimale");
        balance.Minimale = Read(before, "minimale");
        return true;
    }

    /// <summary>Reads a number that the snapshot stores as text or as a JSON number.</summary>
    /// <param name="parent">The object that holds the property.</param>
    /// <param name="name">The name of the property.</param>
    /// <returns>The number, or <see langword="null"/> when the property is missing, null or not a number.</returns>
    public static decimal? Read(JsonElement parent, string name) => StatementJson.Property(parent, name);

    private static string Money(decimal value) => DecimalText.Format(value, DecimalText.AmountScale);
}

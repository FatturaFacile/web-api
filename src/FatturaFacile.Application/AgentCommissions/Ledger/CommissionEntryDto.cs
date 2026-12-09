// <copyright file="CommissionEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// A ledger entry as the client sees it, with the amounts that follow from the stored ones.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="AgentProfileId">The agent profile.</param>
/// <param name="AgentName">The name of the sales representative of the agent.</param>
/// <param name="Role">The role of the entry.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="RuleId">The rule that was applied.</param>
/// <param name="AccrualBasis">The accrual basis.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AccruedOn">The date of accrual.</param>
/// <param name="BaseAmount">The net amount of the line, as text with two decimals.</param>
/// <param name="Rate">The rate applied, as text with four decimals.</param>
/// <param name="CommissionAmount">The commission before credit notes, as text with two decimals.</param>
/// <param name="CreditedAmount">The credited part of the commission, as text with two decimals.</param>
/// <param name="EffectiveAmount">The commission after credit notes, as text with two decimals.</param>
/// <param name="EligibleAmount">The payable part of the effective commission, as text with two decimals.</param>
/// <param name="SettledAmount">The part already paid, as text with two decimals.</param>
/// <param name="PayableAmount">The eligible amount not paid yet, as text with two decimals.</param>
/// <param name="BlockedAmount">The commission that waits for a reconciled collection, as text with two decimals.</param>
/// <param name="CollectedRatio">The collected share of the amount due, as text with six decimals.</param>
/// <param name="ReconciledRatio">The reconciled share of the amount due, as text with six decimals.</param>
/// <param name="Status">The status.</param>
/// <param name="Movements">The movements of the entry; only the single-entry answer carries them.</param>
public sealed record CommissionEntryDto(
    Guid Id,
    Guid AgentProfileId,
    string? AgentName,
    string Role,
    Guid InvoiceId,
    string? InvoiceNumber,
    DateOnly? InvoiceDate,
    Guid? RuleId,
    string AccrualBasis,
    string Currency,
    DateOnly AccruedOn,
    string BaseAmount,
    string? Rate,
    string CommissionAmount,
    string CreditedAmount,
    string EffectiveAmount,
    string EligibleAmount,
    string SettledAmount,
    string PayableAmount,
    string BlockedAmount,
    string CollectedRatio,
    string ReconciledRatio,
    string Status,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<EntryMovementDto>? Movements)
{
    /// <summary>Builds the answer for an entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="agentName">The name of the agent.</param>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <param name="invoiceDate">The date of the invoice.</param>
    /// <param name="movements">The movements, or <see langword="null"/> to leave them out.</param>
    /// <returns>The answer.</returns>
    public static CommissionEntryDto From(
        CommissionEntry entry,
        string? agentName,
        string? invoiceNumber,
        DateOnly? invoiceDate,
        IReadOnlyList<EntryMovementDto>? movements)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var effective = entry.CommissionAmount - entry.CreditedAmount;
        var blocked = string.Equals(entry.AccrualBasis, AccrualBases.Collected, StringComparison.Ordinal) && EntryStatuses.Waiting.Contains(entry.Status, StringComparer.Ordinal)
            ? CommissionMath.Round(Math.Max(0m, effective - entry.EligibleAmount))
            : 0m;
        return new CommissionEntryDto(
            entry.Id,
            entry.AgentProfileId,
            agentName,
            entry.Role,
            entry.InvoiceId,
            invoiceNumber,
            invoiceDate,
            entry.RuleId,
            entry.AccrualBasis,
            entry.Currency,
            entry.AccruedOn,
            DecimalText.Format(entry.BaseAmount, DecimalText.AmountScale),
            DecimalText.FormatOrNull(entry.Rate, DecimalText.RateScale),
            DecimalText.Format(entry.CommissionAmount, DecimalText.AmountScale),
            DecimalText.Format(entry.CreditedAmount, DecimalText.AmountScale),
            DecimalText.Format(CommissionMath.Round(effective), DecimalText.AmountScale),
            DecimalText.Format(entry.EligibleAmount, DecimalText.AmountScale),
            DecimalText.Format(entry.SettledAmount, DecimalText.AmountScale),
            DecimalText.Format(CommissionMath.Round(entry.EligibleAmount - entry.SettledAmount), DecimalText.AmountScale),
            DecimalText.Format(blocked, DecimalText.AmountScale),
            DecimalText.Format(entry.CollectedRatio, CommissionMath.RatioScale),
            DecimalText.Format(entry.ReconciledRatio, CommissionMath.RatioScale),
            entry.Status,
            movements);
    }
}

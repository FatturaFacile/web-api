// <copyright file="ConsolidationSnapshots.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Writes the JSON snapshots a run keeps of its inputs (members, group account mappings, rates and group inputs), of its warnings and
/// of its totals, with snake case property names and amounts and rates as text.
/// </summary>
public static class ConsolidationSnapshots
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Writes the snapshot of the members.
    /// </summary>
    /// <param name="inputs">The inputs of the run.</param>
    /// <returns>The JSON array.</returns>
    public static string Members(ConsolidationInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return JsonSerializer.Serialize(
            inputs.Members.Select(m => new
            {
                TenantId = m.Member.MemberTenantId,
                m.Name,
                OwnershipPercentage = ConsolidationNumbers.Text(m.Member.OwnershipPercentage),
                m.Member.ConsolidationMethod,
                m.Member.IsParent,
                m.Member.HolderTenantId,
                m.Member.FiscalYearOffsetMonths,
                m.Member.ConsolidationBasis,
                TaxRate = m.Member.TaxRate is { } rate ? ConsolidationNumbers.Text(rate) : null,
                m.Ledger.Currency,
            }),
            Options);
    }

    /// <summary>
    /// Writes the snapshot of the group account mappings.
    /// </summary>
    /// <param name="inputs">The inputs of the run.</param>
    /// <returns>The JSON array.</returns>
    public static string Mappings(ConsolidationInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return JsonSerializer.Serialize(
            inputs.Mappings.Select(m => new { m.MemberTenantId, m.AccountId, m.GroupAccountCode, m.GroupAccountName }),
            Options);
    }

    /// <summary>
    /// Writes the snapshot of the exchange rates of the members that report in another currency than the group.
    /// </summary>
    /// <param name="inputs">The inputs of the run.</param>
    /// <returns>The JSON array.</returns>
    public static string Rates(ConsolidationInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return JsonSerializer.Serialize(
            inputs.Members
                .Where(m => !string.Equals(m.Ledger.Currency, inputs.Group.GroupCurrency, StringComparison.OrdinalIgnoreCase))
                .Select(m => new
                {
                    TenantId = m.Member.MemberTenantId,
                    m.Ledger.Currency,
                    inputs.Group.GroupCurrency,
                    ClosingRate = ConsolidationNumbers.RateText(m.ClosingRate),
                    AverageRate = ConsolidationNumbers.RateText(m.AverageRate),
                    Closing = ConsolidationNumbers.RateText(m.ClosingRate),
                    Average = ConsolidationNumbers.RateText(m.AverageRate),
                    Historical = ConsolidationNumbers.RateText(m.HistoricalRate ?? m.ClosingRate),
                }),
            Options);
    }

    /// <summary>
    /// Writes the snapshot of the group inputs: the policies of the group and the identifiers of its relations, acquisitions, dividends and
    /// transactions.
    /// </summary>
    /// <param name="source">The inputs of the run.</param>
    /// <returns>The JSON object.</returns>
    public static string Inputs(ConsolidationInputs source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var group = source.Group;
        return JsonSerializer.Serialize(
            new
            {
                Policies = new
                {
                    group.EliminationDifferencePolicy,
                    group.GoodwillMethod,
                    group.GoodwillAmortisationYears,
                    group.RequireAccountMapping,
                    group.DeferredTaxOnUnrealisedProfit,
                    UnrealisedProfitTaxRate = group.UnrealisedProfitTaxRate is { } rate ? ConsolidationNumbers.Text(rate) : null,
                    group.FairValueFirstYearRule,
                    group.GoodwillTranslation,
                    group.NegativeGoodwillTreatment,
                },
                Relations = source.Relations.Select(r => r.Relation.Id),
                Acquisitions = source.Acquisitions.Select(a => a.Acquisition.Id),
                Dividends = source.Dividends.Select(d => d.Id),
                Transactions = source.Transactions.Select(t => t.Transaction.Id),
            },
            Options);
    }

    /// <summary>
    /// Writes the warnings.
    /// </summary>
    /// <param name="messages">The warnings.</param>
    /// <returns>The JSON array.</returns>
    public static string Warnings(IReadOnlyList<string> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);
        return JsonSerializer.Serialize(messages, Options);
    }

    /// <summary>
    /// Writes the totals.
    /// </summary>
    /// <param name="figures">The totals by name.</param>
    /// <returns>The JSON object.</returns>
    public static string Totals(IReadOnlyDictionary<string, object> figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        return JsonSerializer.Serialize(figures, Options);
    }
}

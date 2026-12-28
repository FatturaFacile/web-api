// <copyright file="RecipientMonthFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Reads the compensations paid in a month and totals their F24 lines.</summary>
/// <param name="settlements">The compensations.</param>
public sealed class RecipientMonthFlow(IRepository<RecipientSettlement> settlements)
{
    /// <summary>Gets the posted compensations of a month, oldest payment first.</summary>
    /// <param name="month">The month, "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The compensations.</returns>
    public async Task<IReadOnlyList<RecipientSettlement>> SettlementsAsync(string month, CancellationToken cancellationToken)
    {
        var rows = await settlements.ListAsync(s => s.AccrualMonth == month && s.Status == RecipientSettlementStatuses.Posted, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.PaymentDate).ThenBy(s => s.Id)];
    }

    /// <summary>Builds the F24 of the Italian compensations of a month.</summary>
    /// <param name="month">The month, "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The F24.</returns>
    public async Task<RecipientF24PreviewDto> F24Async(string month, CancellationToken cancellationToken)
    {
        var rows = (await SettlementsAsync(month, cancellationToken).ConfigureAwait(false))
            .Where(s => string.Equals(s.Jurisdiction, RecipientJurisdictions.Italy, StringComparison.Ordinal))
            .ToList();
        var lines = rows
            .SelectMany(s => s.F24Lines is null ? [] : JsonSerializer.Deserialize<List<RecipientF24LineDto>>(s.F24Lines) ?? [])
            .GroupBy(l => (l.Section, l.TaxCode, l.ReferenceMonth, l.ReferenceYear))
            .OrderBy(g => g.Key.Section, StringComparer.Ordinal)
            .ThenBy(g => g.Key.TaxCode, StringComparer.Ordinal)
            .ThenBy(g => g.Key.ReferenceMonth, StringComparer.Ordinal)
            .ThenBy(g => g.Key.ReferenceYear)
            .Select(g => new RecipientF24PreviewLineDto(g.Key.Section, g.Key.TaxCode, g.Key.ReferenceMonth, g.Key.ReferenceYear, g.Sum(l => l.Amount), g.Count()))
            .ToList();
        return new RecipientF24PreviewDto(month, rows.Min(s => s.F24DueDate), lines, lines.Sum(l => l.Amount));
    }
}

// <copyright file="GetCrmConversionReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Handles <see cref="GetCrmConversionReportQuery"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="sources">The sources.</param>
/// <param name="deals">The deals.</param>
public sealed class GetCrmConversionReportQueryHandler(
    IRepository<CrmLead> leads,
    IRepository<CrmLeadSource> sources,
    IRepository<CrmOpportunity> deals)
    : IRequestHandler<GetCrmConversionReportQuery, CrmConversionReportDto>
{
    /// <inheritdoc/>
    public Task<CrmConversionReportDto> Handle(GetCrmConversionReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Rate(int part, int whole) => whole == 0 ? 0m : Math.Round(part * 100m / whole, 2, MidpointRounding.ToEven);

    private static bool Converted(CrmLead lead) => string.Equals(lead.Status, CrmLeadStatuses.Converted, StringComparison.Ordinal);

    private async Task<CrmConversionReportDto> HandleCoreAsync(GetCrmConversionReportQuery request, CancellationToken cancellationToken)
    {
        var start = request.From?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = request.To?.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var (from, to) = (request.From, request.To);
        var unmerged = await leads.ListAsync(l => l.MergedIntoLeadId == null, cancellationToken).ConfigureAwait(false);
        var captured = unmerged.Where(l => (start is null || l.CreatedAt >= start) && (end is null || l.CreatedAt < end)).ToList();
        string[] outcomes = [CrmOpportunityStatuses.Won, CrmOpportunityStatuses.Lost];
        var decided = await deals.ListAsync(d => outcomes.Contains(d.Status), cancellationToken).ConfigureAwait(false);
        var closed = decided.Where(d => (from is null || d.ActualCloseDate >= from) && (to is null || d.ActualCloseDate <= to)).ToList();
        var names = (await sources.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.Name);
        var converted = captured.Where(Converted).ToList();
        string[] worked = [CrmLeadStatuses.Qualified, CrmLeadStatuses.Converted];
        var qualified = captured.Count(l => worked.Contains(l.Status, StringComparer.Ordinal));
        var days = converted.Where(l => l.ConvertedAt is not null && l.CreatedAt is not null)
            .Select(l => (decimal)(l.ConvertedAt!.Value - l.CreatedAt!.Value).TotalDays)
            .ToList();
        var bySource = captured
            .GroupBy(l => l.LeadSourceId is { } id && names.TryGetValue(id, out var name) ? name : null, StringComparer.Ordinal)
            .Select(g => new CrmSourceConversionDto(g.Key, g.Count(), g.Count(Converted), Rate(g.Count(Converted), g.Count())))
            .OrderByDescending(r => r.Leads)
            .ToList();
        var won = closed.Where(d => string.Equals(d.Status, CrmOpportunityStatuses.Won, StringComparison.Ordinal)).ToList();
        var lost = closed.Where(d => string.Equals(d.Status, CrmOpportunityStatuses.Lost, StringComparison.Ordinal)).ToList();
        return new CrmConversionReportDto(
            new CrmLeadConversionDto(
                captured.Count,
                captured.GroupBy(l => l.Status, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
                qualified,
                converted.Count,
                Rate(qualified, captured.Count),
                Rate(converted.Count, captured.Count),
                days.Count == 0 ? null : Math.Round(days.Average(), 1, MidpointRounding.ToEven),
                bySource),
            new CrmDealConversionDto(
                won.Count,
                lost.Count,
                CrmText.Money(won.Sum(d => d.Amount)),
                CrmText.Money(lost.Sum(d => d.Amount)),
                Rate(won.Count, closed.Count)));
    }
}

// <copyright file="GetRecipientDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GetRecipientDashboardQuery"/>.</summary>
/// <param name="profiles">The recipients.</param>
/// <param name="settlements">The compensations.</param>
/// <param name="certificates">The reduced withholding declarations.</param>
/// <param name="notifications">The INL communications.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRecipientDashboardQueryHandler(
    IRepository<RecipientProfile> profiles,
    IRepository<RecipientSettlement> settlements,
    IRepository<AgentReducedWithholdingCertificate> certificates,
    IRepository<OccasionalInlNotification> notifications,
    IDateTimeProvider clock)
    : IRequestHandler<GetRecipientDashboardQuery, RecipientDashboardDto>
{
    private const int MaxRows = 1000;

    /// <inheritdoc/>
    public Task<RecipientDashboardDto> Handle(GetRecipientDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(RecipientProfile profile, string? search) =>
        search is null
        || profile.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase)
        || (profile.TaxCode?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);

    private async Task<RecipientDashboardDto> HandleCoreAsync(GetRecipientDashboardQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var year = request.Year ?? today.Year;
        var onlyAlerts = string.Equals(request.OnlyAlerts, "1", StringComparison.Ordinal) || string.Equals(request.OnlyAlerts, "true", StringComparison.Ordinal);
        var regime = request.Regime;
        var jurisdiction = request.Jurisdiction;
        var found = await profiles.ListAsync(
            p => (regime == null || p.Regime == regime) && (jurisdiction == null || p.Jurisdiction == jurisdiction),
            cancellationToken).ConfigureAwait(false);
        var posted = (await settlements.ListAsync(s => s.TaxYear == year && s.Status == RecipientSettlementStatuses.Posted, cancellationToken).ConfigureAwait(false))
            .ToLookup(s => s.RecipientProfileId);
        var certified = (await certificates.ListAsync(_ => true, cancellationToken).ConfigureAwait(false))
            .GroupBy(c => c.RecipientProfileId)
            .ToDictionary(g => g.Key, g => g.Max(c => c.ValidTo));
        var sent = (await notifications.ListAsync(n => n.Status == InlNotificationStatuses.Sent, cancellationToken).ConfigureAwait(false))
            .ToLookup(n => n.RecipientProfileId);

        var rows = new List<RecipientDashboardRowDto>();
        foreach (var profile in found.Where(p => Matches(p, request.Search)).OrderBy(p => p.DisplayName, StringComparer.OrdinalIgnoreCase).ThenBy(p => p.Id).Take(MaxRows))
        {
            var causal = profile.CuCausal ?? RecipientRegimes.DefaultCuCausal(profile.Regime, profile.EnasarcoMandate);
            if (request.CuCausal is not null && !string.Equals(causal, request.CuCausal, StringComparison.Ordinal))
            {
                continue;
            }

            var paid = posted[profile.Id].ToList();
            var gross = paid.Sum(s => s.GrossAmount);
            var alerts = RecipientAlerts.Of(profile, year, today, gross, certified.TryGetValue(profile.Id, out var end) ? end : null, sent[profile.Id]);
            if (onlyAlerts && alerts.Count == 0)
            {
                continue;
            }

            rows.Add(new RecipientDashboardRowDto
            {
                Id = profile.Id,
                DisplayName = profile.DisplayName,
                Regime = profile.Regime,
                Jurisdiction = profile.Jurisdiction,
                CuCausal = causal,
                Currency = RecipientRegimes.Currency(profile.Regime),
                TaxCode = profile.TaxCode,
                IsActive = profile.IsActive,
                YtdGross = gross,
                YtdWithheld = paid.Sum(s => s.IrpefWithholding + s.SourceTax),
                Payments = paid.Count,
                Alerts = alerts,
                Thresholds = RecipientThresholds.Of(profile, year, gross),
            });
        }

        return new RecipientDashboardDto(
            rows,
            year,
            rows.Count(r => r.Alerts.Count > 0),
            rows.Where(r => string.Equals(r.Currency, "EUR", StringComparison.Ordinal)).Sum(r => r.YtdGross),
            rows.Where(r => string.Equals(r.Currency, "CHF", StringComparison.Ordinal)).Sum(r => r.YtdGross),
            rows.Count(r => r.Alerts.Contains(RecipientAlerts.InlMissing, StringComparer.Ordinal)));
    }
}

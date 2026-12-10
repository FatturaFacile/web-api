// <copyright file="PreviewBillingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Handles <see cref="PreviewBillingQuery"/>.
/// </summary>
/// <param name="service">The billing service.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class PreviewBillingQueryHandler(RecurringBillingService service, ITenantCalendar calendar) : IRequestHandler<PreviewBillingQuery, BillingPreviewDto>
{
    /// <inheritdoc/>
    public Task<BillingPreviewDto> Handle(PreviewBillingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingPreviewDto> HandleCoreAsync(PreviewBillingQuery request, CancellationToken cancellationToken)
    {
        var cutoff = string.IsNullOrWhiteSpace(request.CutoffDate)
            ? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)
            : DateOnly.ParseExact(request.CutoffDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var items = await service.PreviewAsync(cutoff, cancellationToken).ConfigureAwait(false);
        return new BillingPreviewDto(cutoff, items.Count, items);
    }
}

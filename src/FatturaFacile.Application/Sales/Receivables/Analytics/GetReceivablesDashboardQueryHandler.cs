// <copyright file="GetReceivablesDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="GetReceivablesDashboardQuery"/>.
/// </summary>
/// <param name="builder">The dashboard builder.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work (the open items are synchronized on the way).</param>
public sealed class GetReceivablesDashboardQueryHandler(ReceivablesDashboardBuilder builder, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<GetReceivablesDashboardQuery, ReceivablesDashboardDto>
{
    /// <inheritdoc/>
    public Task<ReceivablesDashboardDto> Handle(GetReceivablesDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivablesDashboardDto> HandleCoreAsync(GetReceivablesDashboardQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var dashboard = await builder.BuildAsync(today, ReceivablesQueryRules.NormalizeCurrency(request.Currency), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return dashboard;
    }
}

// <copyright file="GetCreditDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>Handles <see cref="GetCreditDashboardQuery"/>.</summary>
/// <param name="reader">The dashboard reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetCreditDashboardQueryHandler(CreditDashboardReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetCreditDashboardQuery, CreditDashboardDto>
{
    /// <inheritdoc/>
    public Task<CreditDashboardDto> Handle(GetCreditDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CreditDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(today, cancellationToken).ConfigureAwait(false);
    }
}

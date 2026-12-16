// <copyright file="GetAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>Handles <see cref="GetAgingQuery"/>.</summary>
/// <param name="reader">The exposure reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetAgingQueryHandler(CreditExposureReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetAgingQuery, CreditAgingDto>
{
    /// <inheritdoc/>
    public Task<CreditAgingDto> Handle(GetAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditAgingDto> HandleCoreAsync(GetAgingQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        Guid? customerId = Guid.TryParse(request.CustomerId, out var parsed) ? parsed : null;
        return await reader.AgingAsync(today, customerId, cancellationToken).ConfigureAwait(false);
    }
}

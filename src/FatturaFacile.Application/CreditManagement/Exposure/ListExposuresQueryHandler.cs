// <copyright file="ListExposuresQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>Handles <see cref="ListExposuresQuery"/>.</summary>
/// <param name="reader">The exposure reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ListExposuresQueryHandler(CreditExposureReader reader, ITenantCalendar calendar)
    : IRequestHandler<ListExposuresQuery, IReadOnlyList<ExposureDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ExposureDto>> Handle(ListExposuresQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ExposureDto>> HandleCoreAsync(ListExposuresQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ListAsync(today, request.OverLimitOnly, cancellationToken).ConfigureAwait(false);
    }
}

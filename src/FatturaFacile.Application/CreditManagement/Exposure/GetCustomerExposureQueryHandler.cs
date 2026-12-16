// <copyright file="GetCustomerExposureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>Handles <see cref="GetCustomerExposureQuery"/>.</summary>
/// <param name="reader">The exposure reader.</param>
/// <param name="source">The customer reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetCustomerExposureQueryHandler(CreditExposureReader reader, CustomerScoringSource source, ITenantCalendar calendar)
    : IRequestHandler<GetCustomerExposureQuery, ExposureDto>
{
    /// <inheritdoc/>
    public Task<ExposureDto> Handle(GetCustomerExposureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExposureDto> HandleCoreAsync(GetCustomerExposureQuery request, CancellationToken cancellationToken)
    {
        var names = await source.NamesAsync([request.CustomerId], cancellationToken).ConfigureAwait(false);
        if (!names.ContainsKey(request.CustomerId))
        {
            throw CreditManagementErrors.CustomerNotFound();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ForCustomerAsync(request.CustomerId, today, cancellationToken).ConfigureAwait(false);
    }
}

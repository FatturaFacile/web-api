// <copyright file="GetMunicipalCompensationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetMunicipalCompensationQuery"/>.</summary>
/// <param name="compensation">The cantonal compensation.</param>
/// <param name="clock">The clock.</param>
public sealed class GetMunicipalCompensationQueryHandler(FrontierCompensation compensation, IDateTimeProvider clock)
    : IRequestHandler<GetMunicipalCompensationQuery, FrontierCompensationDto>
{
    /// <inheritdoc/>
    public Task<FrontierCompensationDto> Handle(GetMunicipalCompensationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return compensation.CompensationAsync(request.Filter.Year ?? clock.UtcNow.Year, request.Filter.RegimeOrDefault, cancellationToken);
    }
}

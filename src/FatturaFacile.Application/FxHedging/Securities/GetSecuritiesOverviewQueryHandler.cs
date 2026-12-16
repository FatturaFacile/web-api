// <copyright file="GetSecuritiesOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Handles <see cref="GetSecuritiesOverviewQuery"/>.</summary>
/// <param name="builder">The overview builder.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSecuritiesOverviewQueryHandler(SecuritiesOverviewBuilder builder, IDateTimeProvider clock)
    : IRequestHandler<GetSecuritiesOverviewQuery, SecuritiesOverviewDto>
{
    /// <inheritdoc/>
    public Task<SecuritiesOverviewDto> Handle(GetSecuritiesOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var day = FxQueryValues.Day(request.AsOf) ?? DateOnly.FromDateTime(clock.UtcNow);
        return builder.BuildAsync(day, cancellationToken);
    }
}

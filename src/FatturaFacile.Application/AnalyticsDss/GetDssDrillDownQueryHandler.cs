// <copyright file="GetDssDrillDownQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="GetDssDrillDownQuery"/>.</summary>
/// <param name="builder">The builder.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDssDrillDownQueryHandler(DssDrillDownBuilder builder, IDateTimeProvider clock) : IRequestHandler<GetDssDrillDownQuery, DssDrillDownDto>
{
    /// <inheritdoc/>
    public Task<DssDrillDownDto> Handle(GetDssDrillDownQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(DssPeriodResolver.Resolve(request.Filter, DateOnly.FromDateTime(clock.UtcNow)), request, cancellationToken);
    }
}

// <copyright file="GetDssOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="GetDssOverviewQuery"/>.</summary>
/// <param name="builder">The builder.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDssOverviewQueryHandler(DssOverviewBuilder builder, IDateTimeProvider clock) : IRequestHandler<GetDssOverviewQuery, DssOverviewDto>
{
    /// <inheritdoc/>
    public Task<DssOverviewDto> Handle(GetDssOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(DssPeriodResolver.Resolve(request.Filter, DateOnly.FromDateTime(clock.UtcNow)), cancellationToken);
    }
}

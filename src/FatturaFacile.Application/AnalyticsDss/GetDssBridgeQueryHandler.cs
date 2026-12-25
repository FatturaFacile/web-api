// <copyright file="GetDssBridgeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="GetDssBridgeQuery"/>.</summary>
/// <param name="builder">The builder.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDssBridgeQueryHandler(DssBridgeBuilder builder, IDateTimeProvider clock) : IRequestHandler<GetDssBridgeQuery, DssBridgeDto>
{
    /// <inheritdoc/>
    public Task<DssBridgeDto> Handle(GetDssBridgeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(DssPeriodResolver.Resolve(request.Filter, DateOnly.FromDateTime(clock.UtcNow)), cancellationToken);
    }
}

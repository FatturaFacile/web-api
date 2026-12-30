// <copyright file="GetCorridorMonitorQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GetCorridorMonitorQuery"/>.</summary>
/// <param name="corridors">The monitor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCorridorMonitorQueryHandler(CorridorService corridors, IDateTimeProvider clock)
    : IRequestHandler<GetCorridorMonitorQuery, CorridorMonitorDto>
{
    /// <inheritdoc/>
    public Task<CorridorMonitorDto> Handle(GetCorridorMonitorQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return corridors.MonitorAsync(request.FiscalYear ?? clock.UtcNow.Year, request.AsOf, request.BufferPct, cancellationToken);
    }
}

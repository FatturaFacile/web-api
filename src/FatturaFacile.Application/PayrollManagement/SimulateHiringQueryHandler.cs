// <copyright file="SimulateHiringQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Estimates a hire; nothing is read or stored.</summary>
public sealed class SimulateHiringQueryHandler : IRequestHandler<SimulateHiringQuery, HiringSimulationDto>
{
    /// <inheritdoc/>
    public Task<HiringSimulationDto> Handle(SimulateHiringQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(HiringSimulator.Simulate(request));
    }
}

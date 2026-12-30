// <copyright file="SimulateDssScenarioQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="SimulateDssScenarioQuery"/>.</summary>
/// <param name="builder">The builder.</param>
/// <param name="clock">The clock.</param>
public sealed class SimulateDssScenarioQueryHandler(DssSimulationBuilder builder, IDateTimeProvider clock) : IRequestHandler<SimulateDssScenarioQuery, DssSimulationDto>
{
    /// <inheritdoc/>
    public Task<DssSimulationDto> Handle(SimulateDssScenarioQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var filter = DssPeriodResolver.Resolve(request.Filter, DateOnly.FromDateTime(clock.UtcNow));
        return builder.BuildAsync(filter, request.Scenario!, cancellationToken);
    }
}

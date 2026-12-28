// <copyright file="RunExplorerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Runs a query of the explorer.</summary>
/// <param name="runner">The query runner.</param>
public sealed class RunExplorerQueryHandler(BiQueryRunner runner) : IRequestHandler<RunExplorerQuery, BiQueryOutcomeDto>
{
    /// <inheritdoc />
    public Task<BiQueryOutcomeDto> Handle(RunExplorerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return runner.RunAsync(new BiQueryDefinition(request.Dataset!, request.Spec, request.CalculatedMeasures, request.Pivot), cancellationToken);
    }
}

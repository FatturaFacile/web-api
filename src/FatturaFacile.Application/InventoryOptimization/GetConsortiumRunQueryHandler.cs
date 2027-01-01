// <copyright file="GetConsortiumRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get consortium run query handler.</summary>
/// <param name="runs">The runs.</param>
/// <param name="views">The views.</param>
public sealed class GetConsortiumRunQueryHandler(IRepository<ConsortiumRun> runs, ConsortiumViews views) : IRequestHandler<GetConsortiumRunQuery, ConsortiumRunDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumRunDto> Handle(GetConsortiumRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsortiumRunDto> HandleCoreAsync(GetConsortiumRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("consortium_run_not_found");
        return await views.RunWithLinesAsync(run, cancellationToken).ConfigureAwait(false);
    }
}

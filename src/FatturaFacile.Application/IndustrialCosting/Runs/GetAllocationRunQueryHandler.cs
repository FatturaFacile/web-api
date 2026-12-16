// <copyright file="GetAllocationRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Handles <see cref="GetAllocationRunQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetAllocationRunQueryHandler(IRepository<IndustrialAllocationRun> runs, AllocationRunPresenter presenter)
    : IRequestHandler<GetAllocationRunQuery, AllocationRunDto>
{
    /// <inheritdoc/>
    public Task<AllocationRunDto> Handle(GetAllocationRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AllocationRunDto> HandleCoreAsync(GetAllocationRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.RunNotFound();
        return await presenter.PresentAsync(run, cancellationToken).ConfigureAwait(false);
    }
}

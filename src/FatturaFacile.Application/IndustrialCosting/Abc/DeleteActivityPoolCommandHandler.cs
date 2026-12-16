// <copyright file="DeleteActivityPoolCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Handles <see cref="DeleteActivityPoolCommand"/>.</summary>
/// <param name="pools">The pools.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteActivityPoolCommandHandler(IRepository<AbcActivityPool> pools, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteActivityPoolCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteActivityPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteActivityPoolCommand request, CancellationToken cancellationToken)
    {
        var pool = await pools.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.PoolNotFound();
        pools.Remove(pool);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

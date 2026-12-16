// <copyright file="UpdateActivityPoolCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Handles <see cref="UpdateActivityPoolCommand"/>.</summary>
/// <param name="pools">The pools.</param>
/// <param name="references">The reference checks.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateActivityPoolCommandHandler(IRepository<AbcActivityPool> pools, ActivityPoolReferences references, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateActivityPoolCommand, ActivityPoolDto>
{
    /// <inheritdoc/>
    public Task<ActivityPoolDto> Handle(UpdateActivityPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ActivityPoolDto> HandleCoreAsync(UpdateActivityPoolCommand request, CancellationToken cancellationToken)
    {
        var pool = await pools.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.PoolNotFound();
        ActivityPoolRules.Apply(pool, request);
        await references.EnsureAsync(pool, cancellationToken).ConfigureAwait(false);
        pools.Update(pool);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ActivityPoolDto>(pool);
    }
}

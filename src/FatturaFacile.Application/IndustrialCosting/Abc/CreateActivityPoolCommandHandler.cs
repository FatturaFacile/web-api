// <copyright file="CreateActivityPoolCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Handles <see cref="CreateActivityPoolCommand"/>.</summary>
/// <param name="pools">The pools.</param>
/// <param name="references">The reference checks.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateActivityPoolCommandHandler(IRepository<AbcActivityPool> pools, ActivityPoolReferences references, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateActivityPoolCommand, ActivityPoolDto>
{
    /// <inheritdoc/>
    public Task<ActivityPoolDto> Handle(CreateActivityPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ActivityPoolDto> HandleCoreAsync(CreateActivityPoolCommand request, CancellationToken cancellationToken)
    {
        var pool = new AbcActivityPool();
        ActivityPoolRules.Apply(pool, request);
        await references.EnsureAsync(pool, cancellationToken).ConfigureAwait(false);
        await pools.AddAsync(pool, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ActivityPoolDto>(pool);
    }
}

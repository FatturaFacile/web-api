// <copyright file="CreateWorkCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Creates a work center.</summary>
/// <param name="centers">The centers.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateWorkCenterCommandHandler(IRepository<ManufacturingWorkCenter> centers, WorkCenterReferences references, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateWorkCenterCommand, WorkCenterDto>
{
    /// <inheritdoc/>
    public Task<WorkCenterDto> Handle(CreateWorkCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkCenterDto> HandleCoreAsync(CreateWorkCenterCommand request, CancellationToken cancellationToken)
    {
        var center = new ManufacturingWorkCenter();
        WorkCenterRules.Apply(center, request);
        await references.EnsureConsistentAsync(center, cancellationToken).ConfigureAwait(false);
        await centers.AddAsync(center, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkCenterDto>(center);
    }
}

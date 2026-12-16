// <copyright file="UpdateWorkCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Changes a work center.</summary>
/// <param name="centers">The centers.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateWorkCenterCommandHandler(IRepository<ManufacturingWorkCenter> centers, WorkCenterReferences references, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateWorkCenterCommand, WorkCenterDto>
{
    /// <inheritdoc/>
    public Task<WorkCenterDto> Handle(UpdateWorkCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkCenterDto> HandleCoreAsync(UpdateWorkCenterCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        WorkCenterRules.Apply(center, request);
        await references.EnsureConsistentAsync(center, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkCenterDto>(center);
    }
}

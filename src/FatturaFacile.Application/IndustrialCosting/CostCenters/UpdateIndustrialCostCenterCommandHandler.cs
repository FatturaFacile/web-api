// <copyright file="UpdateIndustrialCostCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Handles <see cref="UpdateIndustrialCostCenterCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateIndustrialCostCenterCommandHandler(IRepository<IndustrialCostCenter> centers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateIndustrialCostCenterCommand, IndustrialCostCenterDto>
{
    /// <inheritdoc/>
    public Task<IndustrialCostCenterDto> Handle(UpdateIndustrialCostCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndustrialCostCenterDto> HandleCoreAsync(UpdateIndustrialCostCenterCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IndustrialCostingErrors.CenterNotFound();
        CostCenterRules.Apply(center, request);
        await CostCenterRules.EnsureConsistentAsync(centers, center, cancellationToken).ConfigureAwait(false);
        centers.Update(center);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IndustrialCostCenterDto>(center);
    }
}

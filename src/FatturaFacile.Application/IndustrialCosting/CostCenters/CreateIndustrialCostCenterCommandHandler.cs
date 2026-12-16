// <copyright file="CreateIndustrialCostCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Handles <see cref="CreateIndustrialCostCenterCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateIndustrialCostCenterCommandHandler(IRepository<IndustrialCostCenter> centers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateIndustrialCostCenterCommand, IndustrialCostCenterDto>
{
    /// <inheritdoc/>
    public Task<IndustrialCostCenterDto> Handle(CreateIndustrialCostCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndustrialCostCenterDto> HandleCoreAsync(CreateIndustrialCostCenterCommand request, CancellationToken cancellationToken)
    {
        var center = new IndustrialCostCenter();
        CostCenterRules.Apply(center, request);
        await CostCenterRules.EnsureConsistentAsync(centers, center, cancellationToken).ConfigureAwait(false);
        await centers.AddAsync(center, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IndustrialCostCenterDto>(center);
    }
}

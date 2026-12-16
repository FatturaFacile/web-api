// <copyright file="CreateCostCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Handles <see cref="CreateCostCenterCommand"/>.</summary>
/// <param name="centers">The cost centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCostCenterCommandHandler(IRepository<ControllingCostCenter> centers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateCostCenterCommand, CostCenterDto>
{
    /// <inheritdoc/>
    public Task<CostCenterDto> Handle(CreateCostCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CostCenterDto> HandleCoreAsync(CreateCostCenterCommand request, CancellationToken cancellationToken)
    {
        var center = new ControllingCostCenter();
        CostCenterRules.Apply(center, request);
        await centers.AddAsync(center, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CostCenterDto>(center);
    }
}

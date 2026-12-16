// <copyright file="UpdateCostCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Handles <see cref="UpdateCostCenterCommand"/>: a move under one of the descendants of the cost center is refused.</summary>
/// <param name="centers">The cost centers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCostCenterCommandHandler(IRepository<ControllingCostCenter> centers, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCostCenterCommand, CostCenterDto>
{
    /// <inheritdoc/>
    public Task<CostCenterDto> Handle(UpdateCostCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CostCenterDto> HandleCoreAsync(UpdateCostCenterCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.CostCenterNotFound();
        if (request.ParentId.Value is { } parent)
        {
            var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            if (CostCenterTree.IsDescendant(all, center.Id, parent))
            {
                throw ControllingErrors.CostCenterCycle();
            }
        }

        CostCenterRules.Apply(center, request);
        centers.Update(center);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CostCenterDto>(center);
    }
}

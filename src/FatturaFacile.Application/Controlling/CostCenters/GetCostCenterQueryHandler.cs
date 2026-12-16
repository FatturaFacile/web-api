// <copyright file="GetCostCenterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Handles <see cref="GetCostCenterQuery"/>.</summary>
/// <param name="centers">The cost centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCostCenterQueryHandler(IRepository<ControllingCostCenter> centers, IMapper mapper)
    : IRequestHandler<GetCostCenterQuery, CostCenterDto>
{
    /// <inheritdoc/>
    public Task<CostCenterDto> Handle(GetCostCenterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CostCenterDto> HandleCoreAsync(GetCostCenterQuery request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.CostCenterNotFound();
        return mapper.Map<CostCenterDto>(center);
    }
}

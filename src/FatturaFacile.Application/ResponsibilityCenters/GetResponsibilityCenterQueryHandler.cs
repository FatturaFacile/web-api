// <copyright file="GetResponsibilityCenterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="GetResponsibilityCenterQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetResponsibilityCenterQueryHandler(IRepository<ResponsibilityCenter> centers, IMapper mapper)
    : IRequestHandler<GetResponsibilityCenterQuery, ResponsibilityCenterDto>
{
    /// <inheritdoc/>
    public Task<ResponsibilityCenterDto> Handle(GetResponsibilityCenterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ResponsibilityCenterDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ResponsibilityCenterErrors.CenterNotFound();
        return mapper.Map<ResponsibilityCenterDto>(center);
    }
}

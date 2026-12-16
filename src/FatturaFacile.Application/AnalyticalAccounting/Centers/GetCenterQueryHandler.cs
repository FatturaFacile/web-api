// <copyright file="GetCenterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="GetCenterQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCenterQueryHandler(IRepository<AnalyticalCenter> centers, IMapper mapper)
    : IRequestHandler<GetCenterQuery, CenterDto>
{
    /// <inheritdoc/>
    public Task<CenterDto> Handle(GetCenterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CenterDto> HandleCoreAsync(GetCenterQuery request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.CenterNotFound();
        return mapper.Map<CenterDto>(center);
    }
}

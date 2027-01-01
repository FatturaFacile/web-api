// <copyright file="GetCrmActivityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="GetCrmActivityQuery"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCrmActivityQueryHandler(
    IRepository<CrmActivity> activities,
    IMapper mapper)
    : IRequestHandler<GetCrmActivityQuery, CrmActivityDto>
{
    /// <inheritdoc/>
    public Task<CrmActivityDto> Handle(GetCrmActivityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmActivityDto> HandleCoreAsync(GetCrmActivityQuery request, CancellationToken cancellationToken)
    {
        var activity = await activities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmActivity), request.Id);
        return mapper.Map<CrmActivityDto>(activity);
    }
}

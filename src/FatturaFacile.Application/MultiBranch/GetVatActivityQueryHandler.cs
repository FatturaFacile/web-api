// <copyright file="GetVatActivityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="GetVatActivityQuery"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetVatActivityQueryHandler(IRepository<SeparateVatActivityArt36> activities, IMapper mapper) : IRequestHandler<GetVatActivityQuery, VatActivityDto>
{
    /// <inheritdoc/>
    public Task<VatActivityDto> Handle(GetVatActivityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatActivityDto> HandleCoreAsync(GetVatActivityQuery request, CancellationToken cancellationToken)
    {
        var activity = await activities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MultiBranchErrors.ActivityNotFound();
        return mapper.Map<VatActivityDto>(activity);
    }
}

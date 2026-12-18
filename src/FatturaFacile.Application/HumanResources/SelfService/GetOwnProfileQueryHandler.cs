// <copyright file="GetOwnProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="GetOwnProfileQuery"/>.</summary>
/// <param name="own">The own record.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOwnProfileQueryHandler(OwnEmployee own, IMapper mapper) : IRequestHandler<GetOwnProfileQuery, OwnProfileDto>
{
    /// <inheritdoc/>
    public Task<OwnProfileDto> Handle(GetOwnProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<OwnProfileDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        mapper.Map<OwnProfileDto>(await own.GetAsync(cancellationToken).ConfigureAwait(false));
}

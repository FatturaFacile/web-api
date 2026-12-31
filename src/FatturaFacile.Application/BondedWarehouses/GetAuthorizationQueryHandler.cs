// <copyright file="GetAuthorizationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="GetAuthorizationQuery"/>.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAuthorizationQueryHandler(IRepository<CustomsWarehouseAuthorization> authorizations, IMapper mapper)
    : IRequestHandler<GetAuthorizationQuery, AuthorizationDto>
{
    /// <inheritdoc/>
    public Task<AuthorizationDto> Handle(GetAuthorizationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuthorizationDto> HandleCoreAsync(GetAuthorizationQuery request, CancellationToken cancellationToken)
    {
        var found = await authorizations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.AuthorizationNotFound();
        return mapper.Map<AuthorizationDto>(found);
    }
}

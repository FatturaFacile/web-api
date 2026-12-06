// <copyright file="ListPasskeysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Handles <see cref="ListPasskeysQuery"/>.
/// </summary>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="credentials">The credential repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPasskeysQueryHandler(ICurrentUserService currentUser, IRepository<WebAuthnCredential> credentials, IMapper mapper)
    : IRequestHandler<ListPasskeysQuery, IReadOnlyList<PasskeyDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PasskeyDto>> Handle(ListPasskeysQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PasskeyDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var rows = await credentials.ListAsync(c => c.UserId == userId && c.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(c => c.CreatedAt).Select(mapper.Map<PasskeyDto>)];
    }
}

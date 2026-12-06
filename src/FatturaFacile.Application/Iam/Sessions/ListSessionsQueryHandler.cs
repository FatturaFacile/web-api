// <copyright file="ListSessionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Handles <see cref="ListSessionsQuery"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="sessions">The session repository.</param>
/// <param name="client">The client of the request.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSessionsQueryHandler(ICurrentUserService currentUser, IRepository<UserSession> sessions, IClientInfo client, IMapper mapper)
    : IRequestHandler<ListSessionsQuery, IReadOnlyList<UserSessionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UserSessionDto>> Handle(ListSessionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<UserSessionDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var rows = await sessions.ListAsync(s => s.UserId == userId && s.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        var currentId = client.CurrentSessionId;
        return
        [
            .. rows
                .OrderByDescending(s => s.LastActivityAt)
                .Select(s =>
                {
                    var dto = mapper.Map<UserSessionDto>(s);
                    return dto with { Current = currentId == s.Id };
                }),
        ];
    }
}

// <copyright file="ListPrivacySensitiveAccessLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.AccessLogs;

/// <summary>
/// Handles <see cref="ListPrivacySensitiveAccessLogsQuery"/>.
/// </summary>
/// <param name="logs">The access log repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPrivacySensitiveAccessLogsQueryHandler(IRepository<PrivacySensitiveAccessLog> logs, IMapper mapper)
    : IRequestHandler<ListPrivacySensitiveAccessLogsQuery, IReadOnlyList<PrivacySensitiveAccessLogDto>>
{
    /// <summary>
    /// The number of lines listed.
    /// </summary>
    public const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacySensitiveAccessLogDto>> Handle(ListPrivacySensitiveAccessLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacySensitiveAccessLogDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await logs.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(l => l.OccurredAt).ThenByDescending(l => l.Id).Take(Limit).Select(mapper.Map<PrivacySensitiveAccessLogDto>)];
    }
}

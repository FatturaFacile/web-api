// <copyright file="ListPrivacyRetentionRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Handles <see cref="ListPrivacyRetentionRunsQuery"/>.
/// </summary>
/// <param name="runs">The run repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPrivacyRetentionRunsQueryHandler(IRepository<PrivacyRetentionRun> runs, IMapper mapper)
    : IRequestHandler<ListPrivacyRetentionRunsQuery, IReadOnlyList<PrivacyRetentionRunDto>>
{
    /// <summary>
    /// The number of runs listed.
    /// </summary>
    public const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacyRetentionRunDto>> Handle(ListPrivacyRetentionRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacyRetentionRunDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await runs.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(r => r.StartedAt).ThenByDescending(r => r.Id).Take(Limit).Select(mapper.Map<PrivacyRetentionRunDto>)];
    }
}

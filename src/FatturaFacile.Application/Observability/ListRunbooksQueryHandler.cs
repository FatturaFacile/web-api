// <copyright file="ListRunbooksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="ListRunbooksQuery"/>.</summary>
/// <param name="runbooks">The runbooks.</param>
/// <param name="rules">The alert rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRunbooksQueryHandler(IRepository<Runbook> runbooks, IRepository<AlertRule> rules, IMapper mapper)
    : IRequestHandler<ListRunbooksQuery, IReadOnlyList<RunbookDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<RunbookDto>> Handle(ListRunbooksQuery request, CancellationToken cancellationToken)
    {
        var found = await runbooks.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var used = await rules.ListAsync(r => r.RunbookId != null, cancellationToken).ConfigureAwait(false);
        var counts = used.GroupBy(r => r.RunbookId!.Value).ToDictionary(g => g.Key, g => g.Count());
        return [.. found.OrderBy(r => r.Title, StringComparer.OrdinalIgnoreCase).Select(r => mapper.Map<RunbookDto>(r) with { RuleCount = counts.GetValueOrDefault(r.Id) })];
    }
}

// <copyright file="ListStatementSchemesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// Handles <see cref="ListStatementSchemesQuery"/>.
/// </summary>
/// <param name="schemes">The scheme repository.</param>
/// <param name="rows">The row repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListStatementSchemesQueryHandler(IRepository<StatementScheme> schemes, IRepository<StatementSchemeRow> rows, IQueryExecutor executor)
    : IRequestHandler<ListStatementSchemesQuery, IReadOnlyList<StatementSchemeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<StatementSchemeDto>> Handle(ListStatementSchemesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<StatementSchemeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var list = await executor.ToListAsync(schemes.Query().OrderBy(s => s.Name), cancellationToken).ConfigureAwait(false);
        if (list.Count == 0)
        {
            return [];
        }

        IReadOnlyCollection<Guid> ids = [.. list.Select(s => s.Id)];
        var allRows = await executor.ToListAsync(rows.Query().Where(r => ids.Contains(r.SchemeId)).OrderBy(r => r.SortOrder), cancellationToken).ConfigureAwait(false);
        var bySchemeId = allRows.ToLookup(r => r.SchemeId);
        return [.. list.Select(s => StatementSchemeDto.From(s, bySchemeId[s.Id]))];
    }
}

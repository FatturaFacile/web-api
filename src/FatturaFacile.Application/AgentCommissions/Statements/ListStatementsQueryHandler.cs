// <copyright file="ListStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="ListStatementsQuery"/>: the statements of the selection by the end of their period and number (latest
/// first), one page of them (Laravel "ListStatementsHandler").
/// </summary>
/// <param name="statements">The statements.</param>
/// <param name="reader">The statement reader.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListStatementsQueryHandler(IRepository<Statement> statements, StatementReader reader, IQueryExecutor executor)
    : IRequestHandler<ListStatementsQuery, StatementPageDto>
{
    /// <summary>The page size when none is requested.</summary>
    public const int DefaultPerPage = 25;

    /// <inheritdoc/>
    public Task<StatementPageDto> Handle(ListStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementPageDto> HandleCoreAsync(ListStatementsQuery query, CancellationToken cancellationToken)
    {
        var agent = QueryText.Uuid(query.AgentProfileId);
        var status = QueryText.Clean(query.Status);
        var year = QueryText.WholeNumber(query.Year);
        var perPage = QueryText.WholeNumber(query.PerPage) ?? DefaultPerPage;
        var page = QueryText.WholeNumber(query.Page) is { } requested and >= 1 ? requested : 1;
        var selection = statements.Query();
        if (agent is { } agentId)
        {
            selection = selection.Where(s => s.AgentProfileId == agentId);
        }

        if (status is not null)
        {
            selection = selection.Where(s => s.Status == status);
        }

        if (year is { } calendarYear)
        {
            var first = new DateOnly(calendarYear, 1, 1);
            var last = new DateOnly(calendarYear, 12, 31);
            selection = selection.Where(s => s.PeriodEnd >= first && s.PeriodEnd <= last);
        }

        var all = await executor.ToListAsync(selection, cancellationToken).ConfigureAwait(false);
        var skipped = (long)(page - 1) * perPage;
        var rows = skipped >= all.Count
            ? []
            : all
                .OrderByDescending(s => s.PeriodEnd)
                .ThenByDescending(s => s.Number, StringComparer.Ordinal)
                .Skip((int)skipped)
                .Take(perPage)
                .ToList();
        var items = await reader.ListAsync(rows, cancellationToken).ConfigureAwait(false);
        return new StatementPageDto(items, page, Math.Max(1, (int)Math.Ceiling(all.Count / (double)perPage)), perPage, all.Count);
    }
}

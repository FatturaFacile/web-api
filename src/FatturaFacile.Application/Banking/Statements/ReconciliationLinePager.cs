// <copyright file="ReconciliationLinePager.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Filters, orders and pages a worklist of bank statement lines (the "reconciliation/transactions" and "reconciliation/exceptions"
/// endpoints): newest booking first, 25 lines per page unless asked otherwise.
/// </summary>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReconciliationLinePager(IQueryExecutor executor, IMapper mapper)
{
    /// <summary>
    /// The page size when none is asked.
    /// </summary>
    public const int DefaultPerPage = 25;

    /// <summary>
    /// The smallest page size.
    /// </summary>
    public const int MinPerPage = 5;

    /// <summary>
    /// The largest page size.
    /// </summary>
    public const int MaxPerPage = 100;

    /// <summary>
    /// Reads an integer sent as text.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <param name="number">The number.</param>
    /// <returns><see langword="true"/> when the text is an integer.</returns>
    public static bool TryReadInt(string? value, out int number) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out number);

    /// <summary>
    /// Applies the common filters to a query of lines.
    /// </summary>
    /// <param name="query">The lines.</param>
    /// <param name="filters">The filters, already validated.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<BankStatementLine> Filter(IQueryable<BankStatementLine> query, IReconciliationLineFilters filters)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(filters);
        if (filters.Direction is { } direction)
        {
            query = query.Where(l => l.Direction == direction);
        }

        if (Guid.TryParse(filters.StatementId, out var statementId))
        {
            query = query.Where(l => l.BankStatementId == statementId);
        }

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            query = query.Where(Searching(filters.Search.Trim().ToLowerInvariant()));
        }

        return query;
    }

    /// <summary>
    /// Builds the text search of the worklists: a case-insensitive "contains" over the description, the references and the
    /// counterpart.
    /// </summary>
    /// <param name="needle">The lower case text to look for.</param>
    /// <returns>The predicate, translated to SQL by EF Core.</returns>
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "A flat chain of OR conditions translated to a single SQL predicate.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    public static Expression<Func<BankStatementLine, bool>> Searching(string needle) => l =>
        (l.Description != null && l.Description.ToLower().Contains(needle))
        || (l.Reference != null && l.Reference.ToLower().Contains(needle))
        || (l.QrReference != null && l.QrReference.ToLower().Contains(needle))
        || (l.CounterpartName != null && l.CounterpartName.ToLower().Contains(needle))
        || (l.CounterpartIban != null && l.CounterpartIban.ToLower().Contains(needle));

    /// <summary>
    /// Orders a filtered query and returns the page the filters ask for.
    /// </summary>
    /// <param name="query">The filtered lines.</param>
    /// <param name="filters">The paging, already validated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<GridPagedResult<BankStatementLineDto>> PageAsync(IQueryable<BankStatementLine> query, IReconciliationLineFilters filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(filters);
        return PageCoreAsync(query, filters, cancellationToken);
    }

    private async Task<GridPagedResult<BankStatementLineDto>> PageCoreAsync(IQueryable<BankStatementLine> query, IReconciliationLineFilters filters, CancellationToken cancellationToken)
    {
        var page = TryReadInt(filters.Page, out var requestedPage) ? requestedPage : 1;
        var perPage = TryReadInt(filters.PerPage, out var requestedPerPage) ? requestedPerPage : DefaultPerPage;
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(static l => l.BookingDate).ThenBy(static l => l.BankStatementId).ThenBy(static l => l.LineNumber).Skip((page - 1) * perPage).Take(perPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<BankStatementLineDto>([.. rows.Select(mapper.Map<BankStatementLineDto>)], total, page, perPage);
    }
}

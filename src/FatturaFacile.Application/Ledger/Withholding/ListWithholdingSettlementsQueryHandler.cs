// <copyright file="ListWithholdingSettlementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Handles <see cref="ListWithholdingSettlementsQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListWithholdingSettlementsQueryHandler(LedgerAccountingAccess access, IRepository<WithholdingSettlement> settlements, IGridQuery gridQuery)
    : IRequestHandler<ListWithholdingSettlementsQuery, GridResult<WithholdingSettlementDto>>
{
    /// <summary>
    /// Gets the columns the grid can sort, filter and group by.
    /// </summary>
    public static GridColumnMap<WithholdingSettlement> Columns { get; } = new GridColumnMap<WithholdingSettlement>()
        .Add("id", s => s.Id)
        .Add("year", s => s.Year)
        .Add("month", s => s.Month)
        .Add("currency", s => s.Currency)
        .Add("total_withheld", s => s.TotalWithheld)
        .Add("total_f24", s => s.TotalF24)
        .Add("due_date", s => s.DueDate)
        .Add("status", s => s.Status)
        .Add("payment_date", s => s.PaymentDate)
        .Add("created_at", s => s.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WithholdingSettlementDto>> Handle(ListWithholdingSettlementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WithholdingSettlementDto>> HandleCoreAsync(ListWithholdingSettlementsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var query = settlements.Query();
        if (request.Year is { } year)
        {
            query = query.Where(s => s.Year == year);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(s => s.Status == status);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderByDescending(s => s.Year).ThenByDescending(s => s.Month), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(s => WithholdingSettlementDto.From(s, lines: null));
    }
}

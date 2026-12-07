// <copyright file="ListTaxSettlementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="ListTaxSettlementsQuery"/>: needs accounting access (Laravel policy "viewAny").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListTaxSettlementsQueryHandler(LedgerAccountingAccess access, IRepository<VatSettlement> settlements, IGridQuery gridQuery)
    : IRequestHandler<ListTaxSettlementsQuery, GridResult<VatSettlementDto>>
{
    /// <summary>
    /// Gets the columns the grid can sort, filter and group by.
    /// </summary>
    public static GridColumnMap<VatSettlement> Columns { get; } = new GridColumnMap<VatSettlement>()
        .Add("id", s => s.Id)
        .Add("settlement_period", s => s.SettlementPeriod)
        .Add("period_type", s => s.PeriodType)
        .Add("year", s => s.Year)
        .Add("period", s => s.Period)
        .Add("period_from", s => s.PeriodFrom)
        .Add("period_to", s => s.PeriodTo)
        .Add("country", s => s.Country)
        .Add("currency", s => s.Currency)
        .Add("regime", s => s.Regime)
        .Add("status", s => s.Status)
        .Add("output_vat_amount", s => s.OutputVatAmount)
        .Add("input_vat_amount", s => s.InputVatAmount)
        .Add("net_vat_payable", s => s.NetVatPayable)
        .Add("net_vat_credit", s => s.NetVatCredit)
        .Add("payable_amount", s => s.PayableAmount)
        .Add("posted_at", s => s.PostedAt)
        .Add("paid_at", s => s.PaidAt)
        .Add("created_at", s => s.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<VatSettlementDto>> Handle(ListTaxSettlementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<VatSettlementDto>> HandleCoreAsync(ListTaxSettlementsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var query = settlements.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(s => s.Status == status);
        }

        if (request.Year is { } year)
        {
            query = query.Where(s => s.Year == year);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderByDescending(s => s.PeriodTo), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(VatSettlementDto.From);
    }
}

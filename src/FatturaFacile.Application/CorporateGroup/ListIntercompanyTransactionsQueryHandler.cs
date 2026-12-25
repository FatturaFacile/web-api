// <copyright file="ListIntercompanyTransactionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="ListIntercompanyTransactionsQuery"/>, newest first unless the grid sorts.</summary>
/// <param name="access">The access rules.</param>
/// <param name="transactions">The operations.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListIntercompanyTransactionsQueryHandler(CorporateAccess access, IRepository<CorporateIntercompanyTransaction> transactions, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListIntercompanyTransactionsQuery, GridResult<IntercompanyTransactionDto>>
{
    private static readonly GridColumnMap<CorporateIntercompanyTransaction> Columns = new GridColumnMap<CorporateIntercompanyTransaction>()
        .Add("reference", t => t.Reference)
        .Add("transaction_type", t => t.TransactionType)
        .Add("transaction_date", t => t.TransactionDate)
        .Add("currency", t => t.Currency)
        .Add("net_amount", t => t.NetAmount)
        .Add("tax_amount", t => t.TaxAmount)
        .Add("gross_amount", t => t.GrossAmount)
        .Add("status", t => t.Status)
        .Add("seller_company_id", t => t.SellerCompanyId)
        .Add("buyer_company_id", t => t.BuyerCompanyId)
        .Add("created_at", t => t.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<IntercompanyTransactionDto>> Handle(ListIntercompanyTransactionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<IntercompanyTransactionDto>> HandleCoreAsync(ListIntercompanyTransactionsQuery request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.IntercompanyView, companyId: null);
        var query = transactions.Query();
        if (actor.ReachableCompanyIds() is { } reachable)
        {
            query = query.Where(t => reachable.Contains(t.SellerCompanyId) || reachable.Contains(t.BuyerCompanyId));
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(t => t.TransactionDate).ThenByDescending(t => t.Id),
            Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Page is { } page
            ? GridResult.FromPage(new GridPagedResult<IntercompanyTransactionDto>(mapper.Map<IReadOnlyList<IntercompanyTransactionDto>>(page.Items), page.Total, page.CurrentPage, page.PerPage))
            : GridResult.FromValues<IntercompanyTransactionDto>(result.Values!);
    }
}

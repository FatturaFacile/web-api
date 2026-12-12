// <copyright file="ListBankAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Handles <see cref="ListBankAccountsQuery"/>: the bank accounts by currency and bank name.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListBankAccountsQueryHandler(IRepository<BankAccount> bankAccounts, IGridQuery gridQuery)
    : IRequestHandler<ListBankAccountsQuery, GridResult<BankAccountDto>>
{
    private static readonly string[] TrueValues = ["1", "true", "on", "yes"];

    /// <inheritdoc/>
    public Task<GridResult<BankAccountDto>> Handle(ListBankAccountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Flag(string? text) => text is not null && TrueValues.Contains(text, StringComparer.OrdinalIgnoreCase);

    private static IQueryable<BankAccount> Narrow(IQueryable<BankAccount> query, ListBankAccountsQuery request)
    {
        if (!string.IsNullOrEmpty(request.Currency))
        {
            var currency = request.Currency.ToUpperInvariant();
            query = query.Where(a => a.Currency == currency);
        }

        if (request.IsActive is not null)
        {
            var active = Flag(request.IsActive);
            query = query.Where(a => a.IsActive == active);
        }

        return query;
    }

    private async Task<GridResult<BankAccountDto>> HandleCoreAsync(ListBankAccountsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(bankAccounts.Query(), request).OrderBy(a => a.Currency).ThenBy(a => a.BankName).ThenBy(a => a.Id);
        var result = await gridQuery.ExecuteAsync(source, BankAccountGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<BankAccountDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(TreasuryPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<BankAccountDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}

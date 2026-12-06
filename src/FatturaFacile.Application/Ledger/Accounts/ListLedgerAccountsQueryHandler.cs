// <copyright file="ListLedgerAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Handles <see cref="ListLedgerAccountsQuery"/> (Laravel "ListAccountsHandler").
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="presenter">The account presenter.</param>
public sealed class ListLedgerAccountsQueryHandler(IRepository<LedgerAccount> accounts, IGridQuery gridQuery, LedgerAccountPresenter presenter)
    : IRequestHandler<ListLedgerAccountsQuery, GridResult<LedgerAccountDto>>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<LedgerAccount> Columns { get; } = new GridColumnMap<LedgerAccount>()
        .Add("id", a => a.Id)
        .Add("account_code", a => a.AccountCode)
        .Add("name", a => a.Name)
        .Add("account_type", a => a.AccountType)
        .Add("normal_balance", a => a.NormalBalance)
        .Add("account_class", a => a.AccountClass)
        .Add("level", a => a.Level)
        .Add("currency", a => a.Currency)
        .Add("is_postable", a => a.IsPostable)
        .Add("is_reconciliation_account", a => a.IsReconciliationAccount)
        .Add("is_system", a => a.IsSystem)
        .Add("is_active", a => a.IsActive)
        .Add("template_code", a => a.TemplateCode)
        .Add("statutory_code", a => a.StatutoryCode)
        .Add("reporting_class", a => a.ReportingClass)
        .Add("created_at", a => a.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<LedgerAccountDto>> Handle(ListLedgerAccountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LedgerAccountDto>> HandleCoreAsync(ListLedgerAccountsQuery request, CancellationToken cancellationToken)
    {
        var query = accounts.Query();
        if (!string.IsNullOrEmpty(request.AccountType))
        {
            var type = request.AccountType;
            query = query.Where(a => a.AccountType == type);
        }

        if (request.IsActive is { } isActive)
        {
            query = query.Where(a => a.IsActive == isActive);
        }

        if (request.IsPostable is { } isPostable)
        {
            query = query.Where(a => a.IsPostable == isPostable);
        }

        if (!string.IsNullOrEmpty(request.TemplateCode))
        {
            var template = request.TemplateCode;
            query = query.Where(a => a.TemplateCode == template);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(a =>
                a.AccountCode.ToLowerInvariant().Contains(term)
                || a.Name.ToLowerInvariant().Contains(term)
                || (a.StatutoryCode ?? string.Empty).ToLowerInvariant().Contains(term));
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(a => a.AccountCode), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var codes = await presenter.CodesForAsync(page.Page?.Items ?? [], cancellationToken).ConfigureAwait(false);
        return page.Map(a => LedgerAccountPresenter.ToDto(a, codes));
    }
}

// <copyright file="GetLedgerAccountTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Handles <see cref="GetLedgerAccountTreeQuery"/> (Laravel "GetAccountTreeHandler").
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="mappings">The mapping repository.</param>
/// <param name="postings">The posting checker.</param>
/// <param name="presenter">The account presenter.</param>
/// <param name="uiCopy">The UI copy reader.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetLedgerAccountTreeQueryHandler(
    IRepository<LedgerAccount> accounts,
    IRepository<LedgerAccountMapping> mappings,
    IAccountPostingChecker postings,
    LedgerAccountPresenter presenter,
    LedgerUiCopy uiCopy,
    IQueryExecutor executor) : IRequestHandler<GetLedgerAccountTreeQuery, LedgerAccountTreeDto>
{
    /// <inheritdoc/>
    public Task<LedgerAccountTreeDto> Handle(GetLedgerAccountTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LedgerAccountTreeNodeDto Node(LedgerAccount account, LedgerReferenceCodes codes, int outgoing, int incoming, bool hasPostings)
    {
        var level = Math.Max(1, account.Level);
        return new LedgerAccountTreeNodeDto(
            account.Id,
            account.AccountCode,
            account.Name,
            account.Description,
            account.AccountType,
            account.NormalBalance,
            account.ParentAccountId,
            level,
            account.HierarchyPath ?? account.AccountCode,
            account.VatCodeId,
            codes.VatCode(account.VatCodeId),
            account.DefaultCostCenterId,
            codes.CostCenter(account.DefaultCostCenterId),
            account.OpenItemsEnabled,
            account.AllowedCurrencies,
            account.IsPostable,
            account.AllowsManualPosting,
            account.IsSystem,
            account.IsActive,
            account.TemplateCode,
            account.StatutoryCode,
            account.ReportingClass,
            account.ReconciliationType,
            outgoing,
            incoming,
            hasPostings,
            []);
    }

    private async Task<LedgerAccountTreeDto> HandleCoreAsync(GetLedgerAccountTreeQuery request, CancellationToken cancellationToken)
    {
        var query = accounts.Query();
        if (!string.IsNullOrEmpty(request.TemplateCode))
        {
            var template = request.TemplateCode;
            query = query.Where(a => a.TemplateCode == template);
        }

        if (!string.IsNullOrEmpty(request.AccountType))
        {
            var type = request.AccountType;
            query = query.Where(a => a.AccountType == type);
        }

        if (request.IsActive is { } isActive)
        {
            query = query.Where(a => a.IsActive == isActive);
        }

        var list = await executor.ToListAsync(query.OrderBy(a => a.AccountCode), cancellationToken).ConfigureAwait(false);
        var allMappings = await mappings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var outgoing = allMappings.GroupBy(m => m.SourceAccountId).ToDictionary(g => g.Key, g => g.Count());
        var incoming = allMappings.Where(m => m.TargetAccountId is not null).GroupBy(m => m.TargetAccountId!.Value).ToDictionary(g => g.Key, g => g.Count());
        var withPostings = await postings.AccountsWithPostingsAsync([.. list.Select(a => a.Id)], cancellationToken).ConfigureAwait(false);
        var codes = await presenter.CodesForAsync(list, cancellationToken).ConfigureAwait(false);
        var flat = list
            .Select(a => Node(a, codes, outgoing.GetValueOrDefault(a.Id), incoming.GetValueOrDefault(a.Id), withPostings.Contains(a.Id)))
            .ToList();

        var (roots, maxDepth) = LedgerAccountTreeBuilder.Build(flat, request.Search, flat.Count == 0 ? 0 : flat.Max(n => n.Level));
        var standards = list
            .Where(a => !string.IsNullOrEmpty(a.TemplateCode))
            .Select(a => a.TemplateCode!)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var copy = await uiCopy.GetAsync(request.Locale, cancellationToken).ConfigureAwait(false);
        var meta = new LedgerAccountTreeMetaDto(list.Count, list.Count(a => a.IsPostable), list.Count(a => a.IsActive), maxDepth, standards, copy);
        return new LedgerAccountTreeDto(roots, meta);
    }
}

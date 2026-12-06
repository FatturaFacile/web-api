// <copyright file="SaveLedgerAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Handles <see cref="SaveLedgerAccountCommand"/> (Laravel "CreateAccountHandler" and "ChartOfAccountService::update").
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="postings">The posting checker.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The account presenter.</param>
public sealed class SaveLedgerAccountCommandHandler(
    IRepository<LedgerAccount> accounts,
    IAccountPostingChecker postings,
    IUnitOfWork unitOfWork,
    LedgerAccountPresenter presenter) : IRequestHandler<SaveLedgerAccountCommand, LedgerAccountDto>
{
    /// <inheritdoc/>
    public Task<LedgerAccountDto> Handle(SaveLedgerAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Changed(Optional<string?> value, string current) =>
        value.Value is { } text && !string.Equals(text, current, StringComparison.Ordinal);

    private static bool Dirty(Optional<bool?> value, bool current, bool isNew) =>
        value.HasValue && (isNew || (value.Value ?? true) != current);

    private static void ApplyPostingFlags(LedgerAccount account, SaveLedgerAccountCommand command, bool isNew)
    {
        var postableDirty = Dirty(command.IsPostable, account.IsPostable, isNew);
        var manualDirty = Dirty(command.AllowsManualPosting, account.AllowsManualPosting, isNew);
        var postable = command.IsPostable.Value ?? true;
        var manual = command.AllowsManualPosting.Value ?? true;
        if (postableDirty && manualDirty)
        {
            account.SetPostingFlags(postable, manual);
        }
        else if (postableDirty)
        {
            account.SetPostable(postable);
        }
        else if (manualDirty)
        {
            account.SetAllowsManualPosting(manual);
        }
    }

    private static void Apply(LedgerAccount account, SaveLedgerAccountCommand command, bool isNew)
    {
        if (command.Description.HasValue)
        {
            account.Describe(command.Description.Value);
        }

        if (command.AccountClass.HasValue)
        {
            account.SetAccountClass(command.AccountClass.Value);
        }

        if (command.AccountType.Value is { } type)
        {
            account.SetAccountType(type);
        }

        if (command.NormalBalance.Value is { } balance)
        {
            account.SetNormalBalance(balance);
        }

        if (command.Currency.HasValue)
        {
            account.SetCurrency(command.Currency.Value);
        }

        if (command.VatCodeId.HasValue)
        {
            account.SetVatCode(command.VatCodeId.Value);
        }

        if (command.DefaultCostCenterId.HasValue)
        {
            account.SetDefaultCostCenter(command.DefaultCostCenterId.Value);
        }

        if (command.OpenItemsEnabled.HasValue)
        {
            account.SetOpenItems(command.OpenItemsEnabled.Value ?? false);
        }

        if (command.AllowedCurrencies.HasValue)
        {
            account.SetAllowedCurrencies(command.AllowedCurrencies.Value);
        }

        ApplyPostingFlags(account, command, isNew);
        if (command.IsReconciliationAccount.HasValue || command.ReconciliationType.HasValue)
        {
            account.SetReconciliation(
                command.IsReconciliationAccount.Or(account.IsReconciliationAccount) ?? false,
                command.ReconciliationType.Or(account.ReconciliationType));
        }

        if (command.IsCostCenterMandatory.HasValue)
        {
            account.SetCostCenterMandatory(command.IsCostCenterMandatory.Value ?? false);
        }

        if (command.IsActive.HasValue)
        {
            account.SetActive(command.IsActive.Value ?? true);
        }

        if (command.TemplateCode.HasValue)
        {
            account.SetTemplateCode(command.TemplateCode.Value);
        }

        if (command.StatutoryCode.HasValue)
        {
            account.SetStatutoryCode(command.StatutoryCode.Value);
        }

        if (command.ReportingClass.HasValue)
        {
            account.SetReportingClass(command.ReportingClass.Value);
        }
    }

    private static Dictionary<Guid, Guid?> ParentMap(IReadOnlyList<LedgerAccount> all) =>
        all.GroupBy(a => a.Id).ToDictionary(g => g.Key, g => g.First().ParentAccountId);

    private async Task<LedgerAccountDto> HandleCoreAsync(SaveLedgerAccountCommand command, CancellationToken cancellationToken)
    {
        var account = command.Id is { } id
            ? await UpdateAsync(id, command, cancellationToken).ConfigureAwait(false)
            : await CreateAsync(command, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(account, cancellationToken).ConfigureAwait(false);
    }

    private async Task<LedgerAccount> CreateAsync(SaveLedgerAccountCommand command, CancellationToken cancellationToken)
    {
        var code = command.AccountCode.Value!;
        var name = command.AccountName.Value ?? command.Name.Value ?? code;
        var account = new LedgerAccount(code, name, command.AccountType.Value!, command.NormalBalance.Value!);
        Apply(account, command, isNew: true);
        if (command.ParentAccountId.Value is { } parentId)
        {
            var parent = await accounts.GetByIdAsync(parentId, cancellationToken).ConfigureAwait(false)
                ?? throw LedgerErrors.AccountMissing();
            account.PlaceUnder(parent);
        }

        await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        return account;
    }

    private async Task<LedgerAccount> UpdateAsync(Guid id, SaveLedgerAccountCommand command, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw LedgerErrors.AccountMissing();
        var changesClass = Changed(command.AccountType, account.AccountType) || Changed(command.NormalBalance, account.NormalBalance);
        var codeChanged = Changed(command.AccountCode, account.AccountCode);
        if ((changesClass || codeChanged) && await postings.HasPostingsAsync(account.Id, cancellationToken).ConfigureAwait(false))
        {
            throw changesClass ? LedgerErrors.TypeLocked(account.AccountCode) : LedgerErrors.CodeLocked(account.AccountCode);
        }

        var parentGiven = command.ParentAccountId.Value is not null;
        var parentChanged = command.ParentAccountId.HasValue && command.ParentAccountId.Value != account.ParentAccountId;
        IReadOnlyList<LedgerAccount> all = [];
        if (parentGiven || parentChanged || codeChanged)
        {
            all = await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            if (command.ParentAccountId.Value is { } wanted
                && AccountHierarchy.CreatesCycle(account.Id, wanted, ParentMap(all)))
            {
                throw LedgerErrors.ParentCycle();
            }
        }

        account.Rename(command.AccountName.Value ?? command.Name.Value ?? account.Name);
        if (command.AccountCode.Value is { } code)
        {
            account.Recode(code);
        }

        Apply(account, command, isNew: false);
        if (parentGiven || parentChanged || codeChanged)
        {
            var parentId = command.ParentAccountId.HasValue ? command.ParentAccountId.Value : account.ParentAccountId;
            account.PlaceUnder(parentId is { } pid ? all.FirstOrDefault(a => a.Id == pid) : null);
            foreach (var descendant in AccountHierarchy.RefreshSubtree(account, all))
            {
                accounts.Update(descendant);
            }
        }

        return account;
    }
}

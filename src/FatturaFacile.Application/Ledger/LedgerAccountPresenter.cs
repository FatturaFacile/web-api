// <copyright file="LedgerAccountPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// Builds the API representation of accounts and mappings (Laravel "ChartOfAccountResource" and "AccountMappingResource"),
/// resolving the codes of VAT codes and cost centers once per set of accounts. Shared by every general ledger slice that returns
/// accounts.
/// </summary>
/// <param name="references">The VAT code and cost center lookup.</param>
public sealed class LedgerAccountPresenter(ILedgerReferenceLookup references)
{
    /// <summary>
    /// Builds the representation of an account.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <param name="codes">The resolved VAT code and cost center codes.</param>
    /// <param name="outgoing">The mappings from the account, or <see langword="null"/> when they are not part of the answer.</param>
    /// <param name="incoming">The mappings to the account, or <see langword="null"/> when they are not part of the answer.</param>
    /// <returns>The representation.</returns>
    public static LedgerAccountDto ToDto(
        LedgerAccount account,
        LedgerReferenceCodes codes,
        IReadOnlyList<LedgerAccountMappingDto>? outgoing = null,
        IReadOnlyList<LedgerAccountMappingDto>? incoming = null)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(codes);
        return new LedgerAccountDto(
            account.Id,
            account.TenantId,
            account.CompanyId,
            account.AccountCode,
            account.Name,
            account.Name,
            account.Description,
            account.AccountClass,
            account.AccountType,
            account.NormalBalance,
            account.ParentAccountId,
            account.Level,
            account.HierarchyPath ?? account.AccountCode,
            account.Currency,
            account.VatCodeId,
            codes.VatCode(account.VatCodeId),
            account.DefaultCostCenterId,
            codes.CostCenter(account.DefaultCostCenterId),
            account.OpenItemsEnabled,
            account.AllowedCurrencies,
            account.IsPostable,
            account.IsReconciliationAccount,
            account.ReconciliationType,
            account.AllowsManualPosting,
            account.IsCostCenterMandatory,
            account.IsSystem,
            account.IsActive,
            account.TemplateCode,
            account.StatutoryCode,
            account.ReportingClass,
            outgoing,
            incoming,
            account.CreatedAt);
    }

    /// <summary>
    /// Builds the representation of a mapping.
    /// </summary>
    /// <param name="mapping">The mapping.</param>
    /// <param name="source">The source account when it is part of the answer, otherwise <see langword="null"/>.</param>
    /// <returns>The representation.</returns>
    public static LedgerAccountMappingDto ToDto(LedgerAccountMapping mapping, LedgerAccount? source = null)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        return new LedgerAccountMappingDto(
            mapping.Id,
            mapping.TenantId,
            mapping.CompanyId,
            mapping.SourceAccountId,
            source?.AccountCode,
            source?.Name,
            mapping.TargetAccountId,
            mapping.SourceStandard,
            mapping.TargetStandard,
            mapping.TargetAccountCode,
            mapping.TargetAccountName,
            mapping.MappingType,
            mapping.IsBidirectional,
            mapping.AllocationPercentage,
            mapping.Notes,
            mapping.IsActive,
            mapping.CreatedAt);
    }

    /// <summary>
    /// Resolves the VAT code and cost center codes of a set of accounts.
    /// </summary>
    /// <param name="accounts">The accounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved codes.</returns>
    public Task<LedgerReferenceCodes> CodesForAsync(IEnumerable<LedgerAccount> accounts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        var list = accounts.ToList();
        IReadOnlyCollection<Guid> vatCodes = [.. list.Where(a => a.VatCodeId is not null).Select(a => a.VatCodeId!.Value).Distinct()];
        IReadOnlyCollection<Guid> costCenters = [.. list.Where(a => a.DefaultCostCenterId is not null).Select(a => a.DefaultCostCenterId!.Value).Distinct()];
        return vatCodes.Count == 0 && costCenters.Count == 0
            ? Task.FromResult(LedgerReferenceCodes.Empty)
            : references.CodesAsync(vatCodes, costCenters, cancellationToken);
    }

    /// <summary>
    /// Builds the representation of one account.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representation, without mappings.</returns>
    public Task<LedgerAccountDto> PresentAsync(LedgerAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return PresentCoreAsync(account, cancellationToken);
    }

    private async Task<LedgerAccountDto> PresentCoreAsync(LedgerAccount account, CancellationToken cancellationToken)
    {
        var codes = await CodesForAsync([account], cancellationToken).ConfigureAwait(false);
        return ToDto(account, codes);
    }
}

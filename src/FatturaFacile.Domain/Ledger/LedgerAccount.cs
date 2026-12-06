// <copyright file="LedgerAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A node of the multi-standard chart of accounts (table "chart_of_accounts", Laravel "Modules\GeneralLedger\Models\ChartOfAccount"):
/// an account with an unlimited parent-child hierarchy, statutory classification and accounting properties. A grouping node
/// (not postable) only structures the chart; a postable account receives journal lines.
/// </summary>
/// <param name="accountCode">The account number, unique among the live accounts of the tenant.</param>
/// <param name="name">The account title.</param>
/// <param name="accountType">The account type (see <see cref="LedgerAccountTypes"/>).</param>
/// <param name="normalBalance">The normal balance (see <see cref="NormalBalances"/>).</param>
public sealed class LedgerAccount(string accountCode, string name, string accountType, string normalBalance) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the account code, of the statutory code, of the template code and of the reconciliation type.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>
    /// The maximum length of the account class.
    /// </summary>
    public const int ClassMaxLength = 30;

    /// <summary>
    /// The maximum length of the reconciliation type.
    /// </summary>
    public const int ReconciliationTypeMaxLength = 20;

    /// <summary>
    /// The length of an ISO currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The account class of an account created without one.
    /// </summary>
    public const string DefaultAccountClass = "standard";

    /// <summary>
    /// The currency of an account created without one.
    /// </summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>
    /// The standard of an account created without one.
    /// </summary>
    public const string DefaultStandard = "it_general_ledger";

    private const string PathSeparator = "/";

    private readonly List<string> _allowedCurrencies = [];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the account number.
    /// </summary>
    public string AccountCode { get; private set; } = CatalogText.Required(accountCode, CodeMaxLength, nameof(accountCode));

    /// <summary>
    /// Gets the account title.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the free description, when any.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the account class (a free label such as "standard").
    /// </summary>
    public string AccountClass { get; private set; } = DefaultAccountClass;

    /// <summary>
    /// Gets the account type.
    /// </summary>
    public string AccountType { get; private set; } = Require(accountType, LedgerAccountTypes.IsValid, nameof(accountType));

    /// <summary>
    /// Gets the normal balance.
    /// </summary>
    public string NormalBalance { get; private set; } = Require(normalBalance, NormalBalances.IsValid, nameof(normalBalance));

    /// <summary>
    /// Gets the standard (chart) the account belongs to.
    /// </summary>
    public string Standard { get; private set; } = DefaultStandard;

    /// <summary>
    /// Gets the parent account, or <see langword="null"/> for a root account.
    /// </summary>
    public Guid? ParentAccountId { get; private set; }

    /// <summary>
    /// Gets the depth in the hierarchy (1 for a root account).
    /// </summary>
    public int Level { get; private set; } = 1;

    /// <summary>
    /// Gets the slash-delimited codes from the root to this account.
    /// </summary>
    public string? HierarchyPath { get; private set; } = CatalogText.Required(accountCode, CodeMaxLength, nameof(accountCode));

    /// <summary>
    /// Gets the currency of the account.
    /// </summary>
    public string Currency { get; private set; } = DefaultCurrency;

    /// <summary>
    /// Gets the default VAT code, when any.
    /// </summary>
    public Guid? VatCodeId { get; private set; }

    /// <summary>
    /// Gets the default cost center, when any.
    /// </summary>
    public Guid? DefaultCostCenterId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the account is managed by open items.
    /// </summary>
    public bool OpenItemsEnabled { get; private set; }

    /// <summary>
    /// Gets the currencies the account accepts; empty means no restriction.
    /// </summary>
    public IReadOnlyList<string> AllowedCurrencies => _allowedCurrencies.AsReadOnly();

    /// <summary>
    /// Gets a value indicating whether the account receives postings (a grouping node does not).
    /// </summary>
    public bool IsPostable { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the account is a reconciliation (control) account.
    /// </summary>
    public bool IsReconciliationAccount { get; private set; }

    /// <summary>
    /// Gets the kind of reconciliation (customer, supplier, bank, ...), when any.
    /// </summary>
    public string? ReconciliationType { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a user may post to the account by hand; kept in step with <see cref="IsPostable"/>.
    /// </summary>
    public bool AllowsManualPosting { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether a posting must carry a cost center.
    /// </summary>
    public bool IsCostCenterMandatory { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the account comes from a template (a system account).
    /// </summary>
    public bool IsSystem { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the account is in use.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the key of the template the account was imported from, when any.
    /// </summary>
    public string? TemplateCode { get; private set; }

    /// <summary>
    /// Gets the statutory code or reference, when any.
    /// </summary>
    public string? StatutoryCode { get; private set; }

    /// <summary>
    /// Gets the reporting class (see <see cref="ReportingClasses"/>), when any.
    /// </summary>
    public string? ReportingClass { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Changes the account code; the caller refreshes the path of the sub-accounts.
    /// </summary>
    /// <param name="code">The new code.</param>
    public void Recode(string code)
    {
        AccountCode = CatalogText.Required(code, CodeMaxLength, nameof(code));
        HierarchyPath = AccountCode;
    }

    /// <summary>
    /// Renames the account.
    /// </summary>
    /// <param name="value">The new title.</param>
    public void Rename(string value) => Name = CatalogText.Required(value, NameMaxLength, nameof(value));

    /// <summary>
    /// Sets the description.
    /// </summary>
    /// <param name="value">The description, or <see langword="null"/> to clear it.</param>
    public void Describe(string? value) => Description = CatalogText.Optional(value, DescriptionMaxLength, nameof(value));

    /// <summary>
    /// Sets the account class.
    /// </summary>
    /// <param name="value">The class; blank restores <see cref="DefaultAccountClass"/>.</param>
    public void SetAccountClass(string? value) => AccountClass = CatalogText.Optional(value, ClassMaxLength, nameof(value)) ?? DefaultAccountClass;

    /// <summary>
    /// Sets the account type.
    /// </summary>
    /// <param name="value">The type (see <see cref="LedgerAccountTypes"/>).</param>
    public void SetAccountType(string value) => AccountType = Require(value, LedgerAccountTypes.IsValid, nameof(value));

    /// <summary>
    /// Sets the normal balance.
    /// </summary>
    /// <param name="value">The balance (see <see cref="NormalBalances"/>).</param>
    public void SetNormalBalance(string value) => NormalBalance = Require(value, NormalBalances.IsValid, nameof(value));

    /// <summary>
    /// Sets the standard the account belongs to.
    /// </summary>
    /// <param name="value">The standard; blank restores <see cref="DefaultStandard"/>.</param>
    public void SetStandard(string? value) => Standard = CatalogText.Optional(value, CodeMaxLength, nameof(value)) ?? DefaultStandard;

    /// <summary>
    /// Sets the currency.
    /// </summary>
    /// <param name="value">The ISO code; blank restores <see cref="DefaultCurrency"/>.</param>
    /// <exception cref="ArgumentException">The code does not have three characters.</exception>
    public void SetCurrency(string? value)
    {
        var code = CatalogText.Optional(value, CurrencyLength, nameof(value));
        if (code is null)
        {
            Currency = DefaultCurrency;
            return;
        }

        Currency = code.Length == CurrencyLength ? code.ToUpperInvariant() : throw new ArgumentException("The currency code must have three characters.", nameof(value));
    }

    /// <summary>
    /// Sets the currencies the account accepts.
    /// </summary>
    /// <param name="currencies">The ISO codes; null or empty lifts the restriction.</param>
    /// <exception cref="ArgumentException">A code does not have three letters.</exception>
    public void SetAllowedCurrencies(IEnumerable<string>? currencies)
    {
        var list = (currencies ?? []).Select(c => c.Trim().ToUpperInvariant()).ToList();
        if (list.Exists(c => c.Length != CurrencyLength || !c.All(char.IsAsciiLetterUpper)))
        {
            throw new ArgumentException("Every currency code must have three letters.", nameof(currencies));
        }

        _allowedCurrencies.Clear();
        _allowedCurrencies.AddRange(list);
    }

    /// <summary>
    /// Sets the default VAT code.
    /// </summary>
    /// <param name="vatCodeId">The VAT code, or <see langword="null"/>.</param>
    public void SetVatCode(Guid? vatCodeId) => VatCodeId = vatCodeId;

    /// <summary>
    /// Sets the default cost center.
    /// </summary>
    /// <param name="costCenterId">The cost center, or <see langword="null"/>.</param>
    public void SetDefaultCostCenter(Guid? costCenterId) => DefaultCostCenterId = costCenterId;

    /// <summary>
    /// Switches the open item management.
    /// </summary>
    /// <param name="enabled">Whether open items are managed.</param>
    public void SetOpenItems(bool enabled) => OpenItemsEnabled = enabled;

    /// <summary>
    /// Sets whether the account is postable; manual posting follows (Laravel keeps the two flags synchronized).
    /// </summary>
    /// <param name="postable">Whether the account receives postings.</param>
    public void SetPostable(bool postable)
    {
        IsPostable = postable;
        AllowsManualPosting = postable;
    }

    /// <summary>
    /// Sets whether a user may post by hand; the postable flag follows.
    /// </summary>
    /// <param name="allowed">Whether manual posting is allowed.</param>
    public void SetAllowsManualPosting(bool allowed)
    {
        AllowsManualPosting = allowed;
        IsPostable = allowed;
    }

    /// <summary>
    /// Sets the postable flag and the manual posting flag independently (Laravel only keeps them in step when one of them changes).
    /// </summary>
    /// <param name="postable">Whether the account receives postings.</param>
    /// <param name="allowsManualPosting">Whether a user may post by hand.</param>
    public void SetPostingFlags(bool postable, bool allowsManualPosting)
    {
        IsPostable = postable;
        AllowsManualPosting = allowsManualPosting;
    }

    /// <summary>
    /// Sets the reconciliation flag and kind.
    /// </summary>
    /// <param name="isReconciliation">Whether the account is a reconciliation account.</param>
    /// <param name="type">The kind of reconciliation, or <see langword="null"/>.</param>
    public void SetReconciliation(bool isReconciliation, string? type)
    {
        IsReconciliationAccount = isReconciliation;
        ReconciliationType = CatalogText.Optional(type, ReconciliationTypeMaxLength, nameof(type));
    }

    /// <summary>
    /// Sets whether a posting must carry a cost center.
    /// </summary>
    /// <param name="mandatory">Whether the cost center is mandatory.</param>
    public void SetCostCenterMandatory(bool mandatory) => IsCostCenterMandatory = mandatory;

    /// <summary>
    /// Marks the account as created from a template.
    /// </summary>
    /// <param name="isSystem">Whether the account is a system account.</param>
    public void SetSystem(bool isSystem) => IsSystem = isSystem;

    /// <summary>
    /// Sets whether the account is in use.
    /// </summary>
    /// <param name="active">Whether the account is active.</param>
    public void SetActive(bool active) => IsActive = active;

    /// <summary>
    /// Sets the template key.
    /// </summary>
    /// <param name="value">The key, or <see langword="null"/>.</param>
    public void SetTemplateCode(string? value) => TemplateCode = CatalogText.Optional(value, CodeMaxLength, nameof(value));

    /// <summary>
    /// Sets the statutory code.
    /// </summary>
    /// <param name="value">The code, or <see langword="null"/>.</param>
    public void SetStatutoryCode(string? value) => StatutoryCode = CatalogText.Optional(value, CodeMaxLength, nameof(value));

    /// <summary>
    /// Sets the reporting class.
    /// </summary>
    /// <param name="value">The class (see <see cref="ReportingClasses"/>), or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">The value is not a reporting class.</exception>
    public void SetReportingClass(string? value) =>
        ReportingClass = string.IsNullOrWhiteSpace(value) ? null : Require(value, ReportingClasses.IsValid, nameof(value));

    /// <summary>
    /// Places the account under a parent and recomputes its depth and path (Laravel "saving" hook of the model).
    /// </summary>
    /// <param name="parent">The parent, or <see langword="null"/> to make the account a root.</param>
    public void PlaceUnder(LedgerAccount? parent)
    {
        ParentAccountId = parent?.Id;
        if (parent is null)
        {
            Level = 1;
            HierarchyPath = AccountCode;
            return;
        }

        Level = parent.Level + 1;
        var parentPath = string.IsNullOrEmpty(parent.HierarchyPath) ? parent.AccountCode : parent.HierarchyPath;
        HierarchyPath = parentPath + PathSeparator + AccountCode;
    }

    private static string Require(string? value, Func<string?, bool> isValid, string parameterName) =>
        isValid(value) ? value! : throw new ArgumentException("The value is not accepted.", parameterName);
}

// <copyright file="RebateAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// A volume rebate agreement with a customer (sales: the company owes the rebate) or a supplier (purchases: the supplier owes it), table
/// "rebate_agreements" (Laravel "RebateAgreement"). The rebate follows the tiers of the invoiced volume of the agreement period. A draft
/// is freely editable; once active only the name, the notes and the end date can change.
/// </summary>
public sealed class RebateAgreement : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 160;

    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The length of a currency code.</summary>
    public const int CurrencyLength = 3;

    /// <summary>The most tiers an agreement can have.</summary>
    public const int MaxTiers = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="RebateAgreement"/> class, a draft.
    /// </summary>
    /// <param name="code">The code, unique in the company.</param>
    /// <param name="name">The name.</param>
    /// <param name="terms">The terms.</param>
    public RebateAgreement(string code, string name, RebateAgreementTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        Status = RebateAgreementStatuses.Draft;
        Version = 1;
        Direction = string.Empty;
        TierMode = string.Empty;
        Currency = string.Empty;
        RebateType = string.Empty;
        AccrualFrequency = string.Empty;
        Redefine(terms);
    }

    /// <summary>Initializes a new instance of the <see cref="RebateAgreement"/> class for the persistence layer.</summary>
    private RebateAgreement()
    {
        Code = string.Empty;
        Name = string.Empty;
        Direction = RebateDirections.Sales;
        TierMode = RebateTierModes.Retroactive;
        Currency = "EUR";
        Status = RebateAgreementStatuses.Draft;
        RebateType = RebateTypes.TieredVolume;
        AccrualFrequency = RebateAccrualFrequencies.Monthly;
        Version = 1;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets who owes the rebate.</summary>
    public string Direction { get; private set; }

    /// <summary>Gets the customer or supplier.</summary>
    public Guid ContactId { get; private set; }

    /// <summary>Gets how the scale of tiers is applied.</summary>
    public string TierMode { get; private set; }

    /// <summary>Gets the first day of the agreement.</summary>
    public DateOnly StartsOn { get; private set; }

    /// <summary>Gets the last day of the agreement.</summary>
    public DateOnly EndsOn { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the supplier blanket contract the programme belongs to.</summary>
    public Guid? SupplierContractId { get; private set; }

    /// <summary>Gets the kind of programme.</summary>
    public string RebateType { get; private set; }

    /// <summary>Gets the spend that unlocks the fixed bonus.</summary>
    public decimal? FixedBonusTarget { get; private set; }

    /// <summary>Gets the fixed bonus.</summary>
    public decimal? FixedBonusAmount { get; private set; }

    /// <summary>Gets how often the rebate is accrued.</summary>
    public string AccrualFrequency { get; private set; }

    /// <summary>Gets the ledger account of the accrual.</summary>
    public Guid? AccrualAccountId { get; private set; }

    /// <summary>Gets the ledger account of the income.</summary>
    public Guid? IncomeAccountId { get; private set; }

    /// <summary>Gets the version, raised by every change, to detect concurrent edits.</summary>
    public int Version { get; private set; }

    /// <summary>
    /// Gets the lock version: raised by every accrual, run, settlement and proposal step on the agreement and used as the optimistic
    /// concurrency token, so two simultaneous steps cannot both be saved (the Laravel "lockForUpdate").
    /// </summary>
    public int LockVersion { get; private set; }

    /// <summary>Gets a value indicating whether the agreement is a draft.</summary>
    public bool IsDraft => string.Equals(Status, RebateAgreementStatuses.Draft, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether the supplier owes the rebate.</summary>
    public bool IsPurchase => string.Equals(Direction, RebateDirections.Purchase, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Replaces the structure of the agreement; the caller allows it for a draft only.</summary>
    /// <param name="terms">The new terms.</param>
    /// <exception cref="ArgumentOutOfRangeException">A direction, tier mode, rebate type or accrual frequency is unknown.</exception>
    public void Redefine(RebateAgreementTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Direction = RebateDirections.All.Contains(terms.Direction, StringComparer.Ordinal) ? terms.Direction : throw new ArgumentOutOfRangeException(nameof(terms), terms.Direction, "Unknown direction.");
        TierMode = RebateTierModes.All.Contains(terms.TierMode, StringComparer.Ordinal) ? terms.TierMode : throw new ArgumentOutOfRangeException(nameof(terms), terms.TierMode, "Unknown tier mode.");
        RebateType = RebateTypes.All.Contains(terms.RebateType, StringComparer.Ordinal) ? terms.RebateType : throw new ArgumentOutOfRangeException(nameof(terms), terms.RebateType, "Unknown rebate type.");
        AccrualFrequency = RebateAccrualFrequencies.All.Contains(terms.AccrualFrequency, StringComparer.Ordinal) ? terms.AccrualFrequency : throw new ArgumentOutOfRangeException(nameof(terms), terms.AccrualFrequency, "Unknown accrual frequency.");
        Currency = CatalogText.Required(terms.Currency, CurrencyLength, nameof(terms)).ToUpperInvariant();
        Notes = CatalogText.Optional(terms.Notes, NotesMaxLength, nameof(terms));
        ContactId = terms.ContactId;
        StartsOn = terms.StartsOn;
        EndsOn = terms.EndsOn;
        SupplierContractId = terms.SupplierContractId;
        FixedBonusTarget = terms.FixedBonusTarget is { } target ? Math.Round(target, 2, MidpointRounding.AwayFromZero) : null;
        FixedBonusAmount = terms.FixedBonusAmount is { } amount ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : null;
        AccrualAccountId = terms.AccrualAccountId;
        IncomeAccountId = terms.IncomeAccountId;
    }

    /// <summary>Renames the agreement.</summary>
    /// <param name="name">The name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>Changes the code.</summary>
    /// <param name="code">The code.</param>
    public void Recode(string code) => Code = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>Changes the notes.</summary>
    /// <param name="notes">The notes, or <see langword="null"/> to clear them.</param>
    public void Annotate(string? notes) => Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));

    /// <summary>Changes the end date.</summary>
    /// <param name="endsOn">The last day.</param>
    public void SetEndsOn(DateOnly endsOn) => EndsOn = endsOn;

    /// <summary>Changes the ledger accounts of the accrual and the income.</summary>
    /// <param name="accrualAccountId">The accrual account.</param>
    /// <param name="incomeAccountId">The income account.</param>
    public void SetAccounts(Guid? accrualAccountId, Guid? incomeAccountId)
    {
        AccrualAccountId = accrualAccountId;
        IncomeAccountId = incomeAccountId;
    }

    /// <summary>Changes how often the rebate is accrued.</summary>
    /// <param name="frequency">The frequency.</param>
    /// <exception cref="ArgumentOutOfRangeException">The frequency is unknown.</exception>
    public void SetAccrualFrequency(string frequency) =>
        AccrualFrequency = RebateAccrualFrequencies.All.Contains(frequency, StringComparer.Ordinal) ? frequency : throw new ArgumentOutOfRangeException(nameof(frequency), frequency, "Unknown accrual frequency.");

    /// <summary>Raises the version after a change.</summary>
    public void BumpVersion() => Version++;

    /// <summary>
    /// Takes the optimistic lock of the agreement: the step that calls it is saved only if nobody else saved a step on the agreement since it
    /// was read.
    /// </summary>
    public void TakeLock() => LockVersion++;

    /// <summary>Locks the structure: the draft becomes active.</summary>
    public void Activate() => Status = RebateAgreementStatuses.Active;

    /// <summary>Stops the accruals: the active agreement becomes closed.</summary>
    public void Close() => Status = RebateAgreementStatuses.Closed;
}

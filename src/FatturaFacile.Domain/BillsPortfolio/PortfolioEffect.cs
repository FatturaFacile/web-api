// <copyright file="PortfolioEffect.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// A cheque or a bill of exchange of the portfolio, table "portfolio_effects" (Laravel "PortfolioEffect").
/// </summary>
public sealed class PortfolioEffect : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest effect number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortfolioEffect"/> class, in the vault.
    /// </summary>
    /// <param name="protocolNumber">The progressive number of the vault.</param>
    /// <param name="effectType">The kind of instrument.</param>
    /// <param name="effectNumber">The number written on the instrument.</param>
    /// <param name="issueDate">The issue date.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="amount">The nominal amount.</param>
    /// <param name="currency">The currency.</param>
    public PortfolioEffect(string protocolNumber, string effectType, string effectNumber, DateOnly issueDate, DateOnly dueDate, decimal amount, string currency)
    {
        ProtocolNumber = CatalogText.Required(protocolNumber, 20, nameof(protocolNumber));
        EffectType = CatalogText.Required(effectType, 30, nameof(effectType));
        Direction = EffectTypes.DirectionOf(effectType);
        Status = EffectStatuses.InPortfolio;
        EffectNumber = CatalogText.Required(effectNumber, NumberMaxLength, nameof(effectNumber));
        IssueDate = issueDate;
        DueDate = dueDate;
        Amount = amount;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        StampDutyStatus = StampStatuses.NotDue;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PortfolioEffect"/> class for the persistence layer.
    /// </summary>
    private PortfolioEffect()
    {
        ProtocolNumber = string.Empty;
        EffectType = string.Empty;
        Direction = string.Empty;
        Status = string.Empty;
        EffectNumber = string.Empty;
        Currency = string.Empty;
        StampDutyStatus = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the progressive number of the vault.</summary>
    public string ProtocolNumber { get; }

    /// <summary>Gets the kind of instrument.</summary>
    public string EffectType { get; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the number written on the instrument.</summary>
    public string EffectNumber { get; }

    /// <summary>Gets the issue date.</summary>
    public DateOnly IssueDate { get; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; }

    /// <summary>Gets the nominal amount.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the place of payment.</summary>
    public string? PaymentPlace { get; private set; }

    /// <summary>Gets the bank the effect is domiciled at.</summary>
    public string? DomicileBankName { get; private set; }

    /// <summary>Gets the Italian bank code.</summary>
    public string? Abi { get; private set; }

    /// <summary>Gets the Italian branch code.</summary>
    public string? Cab { get; private set; }

    /// <summary>Gets the IBAN.</summary>
    public string? Iban { get; private set; }

    /// <summary>Gets the Swiss bank clearing number.</summary>
    public string? SwissIid { get; private set; }

    /// <summary>Gets the BIC.</summary>
    public string? Bic { get; private set; }

    /// <summary>Gets the customer of a receivable effect.</summary>
    public Guid? CustomerId { get; private set; }

    /// <summary>Gets the supplier of a payable bill.</summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>Gets the drawer.</summary>
    public string? DrawerName { get; private set; }

    /// <summary>Gets the drawee.</summary>
    public string? DraweeName { get; private set; }

    /// <summary>Gets the payee.</summary>
    public string? PayeeName { get; private set; }

    /// <summary>Gets the stamp duty rate per mille applied.</summary>
    public decimal StampRatePerMille { get; private set; }

    /// <summary>Gets the statutory stamp duty.</summary>
    public decimal StampDutyExpected { get; private set; }

    /// <summary>Gets the stamp duty declared on the instrument.</summary>
    public decimal? StampDutyDeclared { get; private set; }

    /// <summary>Gets the compliance of the stamp duty.</summary>
    public string StampDutyStatus { get; private set; }

    /// <summary>Gets the value days.</summary>
    public int ValueDays { get; private set; }

    /// <summary>Gets the effect this one renews.</summary>
    public Guid? RenewedFromEffectId { get; private set; }

    /// <summary>Gets the deferral interest of a renewal.</summary>
    public decimal RenewalInterestAmount { get; private set; }

    /// <summary>Gets the bank list the effect is in.</summary>
    public Guid? CurrentListId { get; private set; }

    /// <summary>Gets the supplier the effect was endorsed to.</summary>
    public Guid? EndorsedToSupplierId { get; private set; }

    /// <summary>Gets the day of the endorsement.</summary>
    public DateOnly? EndorsedAt { get; private set; }

    /// <summary>Gets the bank account of the company.</summary>
    public Guid? BankAccountId { get; private set; }

    /// <summary>Gets the day the effect was closed.</summary>
    public DateOnly? SettledAt { get; private set; }

    /// <summary>Gets the ledger entry of the registration.</summary>
    public Guid? RegistrationJournalEntryId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets a value indicating whether the details of the effect can still be changed.</summary>
    public bool IsEditable => string.Equals(Status, EffectStatuses.InPortfolio, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Names the party: the customer of a receivable effect or the supplier of a payable bill.</summary>
    /// <param name="partyId">The contact.</param>
    public void SetParty(Guid partyId)
    {
        if (string.Equals(Direction, EffectDirections.Receivable, StringComparison.Ordinal))
        {
            CustomerId = partyId;
        }
        else
        {
            SupplierId = partyId;
        }
    }

    /// <summary>Stores the details that do not change the accounting.</summary>
    /// <param name="details">The details.</param>
    public void Describe(EffectDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        PaymentPlace = details.PaymentPlace;
        DomicileBankName = details.DomicileBankName;
        Abi = details.Abi;
        Cab = details.Cab;
        Iban = details.Iban;
        SwissIid = details.SwissIid;
        Bic = details.Bic;
        DrawerName = details.DrawerName;
        DraweeName = details.DraweeName;
        PayeeName = details.PayeeName;
        ValueDays = details.ValueDays;
        BankAccountId = details.BankAccountId;
        Notes = details.Notes;
    }

    /// <summary>Gets the current details.</summary>
    /// <returns>The details.</returns>
    public EffectDetails Details() => new(PaymentPlace, DomicileBankName, Abi, Cab, Iban, SwissIid, Bic, DrawerName, DraweeName, PayeeName, ValueDays, BankAccountId, Notes);

    /// <summary>Stores the stamp duty check.</summary>
    /// <param name="stamp">The assessment.</param>
    public void SetStamp(StampAssessment stamp)
    {
        ArgumentNullException.ThrowIfNull(stamp);
        StampRatePerMille = stamp.RatePerMille;
        StampDutyExpected = stamp.Expected;
        StampDutyDeclared = stamp.Declared;
        StampDutyStatus = stamp.Status;
    }

    /// <summary>Endorses the effect to a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="date">The day of the endorsement.</param>
    public void Endorse(Guid supplierId, DateOnly date)
    {
        Status = EffectStatuses.Endorsed;
        EndorsedToSupplierId = supplierId;
        EndorsedAt = date;
    }

    /// <summary>Closes the effect: collected, paid or renewed.</summary>
    /// <param name="status">The final status.</param>
    /// <param name="date">The day of the closing.</param>
    /// <param name="bankAccountId">The bank account, kept when not given.</param>
    public void Close(string status, DateOnly date, Guid? bankAccountId = null)
    {
        Status = status;
        SettledAt = date;
        BankAccountId = bankAccountId ?? BankAccountId;
    }

    /// <summary>Moves a returned effect to its exception status.</summary>
    /// <param name="status">Recalled, unpaid or protested.</param>
    public void MarkReturned(string status)
    {
        Status = status;
        CurrentListId = null;
    }

    /// <summary>Reserves the effect for a presentation list.</summary>
    /// <param name="listId">The list.</param>
    public void Reserve(Guid listId) => CurrentListId = listId;

    /// <summary>Frees the effect of a deleted draft list.</summary>
    public void Unreserve() => CurrentListId = null;

    /// <summary>Marks the effect as presented to the bank with its list.</summary>
    /// <param name="status">The status of the list type.</param>
    /// <param name="bankAccountId">The bank account of the list.</param>
    public void Present(string status, Guid bankAccountId)
    {
        Status = status;
        BankAccountId = bankAccountId;
    }

    /// <summary>Marks the effect as the renewal of another one.</summary>
    /// <param name="originalId">The renewed effect.</param>
    /// <param name="interest">The deferral interest.</param>
    public void Renews(Guid originalId, decimal interest)
    {
        RenewedFromEffectId = originalId;
        RenewalInterestAmount = interest;
    }

    /// <summary>Links the ledger entry of the registration.</summary>
    /// <param name="journalEntryId">The entry.</param>
    public void LinkRegistrationEntry(Guid journalEntryId) => RegistrationJournalEntryId = journalEntryId;
}

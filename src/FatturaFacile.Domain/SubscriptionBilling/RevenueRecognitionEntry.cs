// <copyright file="RevenueRecognitionEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The revenue an obligation recognized in a month (table "sub_revenue_recognition_entries", Laravel "RevenueRecognitionEntry"), with
/// the ledger entry that booked it and a hash that makes a change visible.
/// </summary>
public sealed class RevenueRecognitionEntry : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RevenueRecognitionEntry"/> class.
    /// </summary>
    /// <param name="performanceObligationId">The obligation.</param>
    /// <param name="recognitionDate">The month recognized, as its last day.</param>
    /// <param name="amount">The amount recognized.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="journalEntryId">The ledger entry.</param>
    /// <param name="auditHash">The SHA-256 of the obligation, the month, the amount and the entry.</param>
    public RevenueRecognitionEntry(Guid performanceObligationId, DateOnly recognitionDate, decimal amount, string currency, Guid? journalEntryId, string auditHash)
    {
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(auditHash);
        PerformanceObligationId = performanceObligationId;
        RecognitionDate = recognitionDate;
        Amount = SubscriptionMoney.Round2(amount);
        Currency = currency;
        GlJournalEntryId = journalEntryId;
        AuditHash = auditHash;
    }

    /// <summary>Initializes a new instance of the <see cref="RevenueRecognitionEntry"/> class for the persistence layer.</summary>
    private RevenueRecognitionEntry()
    {
        Currency = "EUR";
        AuditHash = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the obligation.</summary>
    public Guid PerformanceObligationId { get; }

    /// <summary>Gets the month recognized, as its last day.</summary>
    public DateOnly RecognitionDate { get; }

    /// <summary>Gets the amount recognized.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the ledger entry.</summary>
    public Guid? GlJournalEntryId { get; }

    /// <summary>Gets the hash that makes a change visible.</summary>
    public string AuditHash { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}

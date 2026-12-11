// <copyright file="PerformanceObligation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A performance obligation of a revenue contract (table "sub_performance_obligations", Laravel "PerformanceObligation"): one line of
/// an invoice or credit note, recognized over its service period or at a point in time.
/// </summary>
public sealed class PerformanceObligation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The recognition over the service period.</summary>
    public const string OverTime = "straight_line_over_time";

    /// <summary>The recognition at the end of the month of the start day.</summary>
    public const string PointInTime = "point_in_time";

    /// <summary>The status of an obligation with revenue still to recognize.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The status of an obligation that is fully recognized.</summary>
    public const string Satisfied = "satisfied";

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="PerformanceObligation"/> class.
    /// </summary>
    /// <param name="revenueContractId">The revenue contract.</param>
    /// <param name="pobCode">The code.</param>
    /// <param name="terms">The line, the service period, the accounts and the document.</param>
    public PerformanceObligation(Guid revenueContractId, string pobCode, ObligationTerms terms)
    {
        ArgumentNullException.ThrowIfNull(pobCode);
        ArgumentNullException.ThrowIfNull(terms);
        RevenueContractId = revenueContractId;
        PobCode = pobCode;
        Description = terms.Description.Length > DescriptionMaxLength ? terms.Description[..DescriptionMaxLength] : terms.Description;
        StandaloneSellingPrice = SubscriptionMoney.Round2(terms.Amount);
        AllocatedTransactionPrice = StandaloneSellingPrice;
        DeferredRevenueBalance = StandaloneSellingPrice;
        RecognitionMethod = terms.RecognitionMethod;
        StartDate = terms.StartDate;
        EndDate = terms.EndDate;
        GlRevenueAccountId = terms.RevenueAccountId;
        GlDeferredAccountId = terms.DeferredAccountId;
        InvoiceScheduleId = terms.InvoiceScheduleId;
        SourceDocumentType = terms.SourceDocumentType;
        SourceDocumentId = terms.SourceDocumentId;
        Status = InProgress;
    }

    /// <summary>Initializes a new instance of the <see cref="PerformanceObligation"/> class for the persistence layer.</summary>
    private PerformanceObligation()
    {
        PobCode = string.Empty;
        Description = string.Empty;
        RecognitionMethod = OverTime;
        Status = InProgress;
        SourceDocumentType = "invoice";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the revenue contract.</summary>
    public Guid RevenueContractId { get; }

    /// <summary>Gets the code.</summary>
    public string PobCode { get; }

    /// <summary>Gets the description.</summary>
    public string Description { get; }

    /// <summary>Gets the standalone selling price: the net amount of the line.</summary>
    public decimal StandaloneSellingPrice { get; }

    /// <summary>Gets the transaction price allocated to the obligation.</summary>
    public decimal AllocatedTransactionPrice { get; }

    /// <summary>Gets the recognition method.</summary>
    public string RecognitionMethod { get; }

    /// <summary>Gets the first day of the service.</summary>
    public DateOnly StartDate { get; }

    /// <summary>Gets the last day of the service.</summary>
    public DateOnly EndDate { get; }

    /// <summary>Gets the revenue recognized so far.</summary>
    public decimal RecognizedRevenueToDate { get; private set; }

    /// <summary>Gets the revenue still deferred.</summary>
    public decimal DeferredRevenueBalance { get; private set; }

    /// <summary>Gets the revenue account.</summary>
    public Guid GlRevenueAccountId { get; }

    /// <summary>Gets the deferred revenue account.</summary>
    public Guid GlDeferredAccountId { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the billed period that carries it.</summary>
    public Guid? InvoiceScheduleId { get; }

    /// <summary>Gets the kind of document.</summary>
    public string SourceDocumentType { get; }

    /// <summary>Gets the document.</summary>
    public Guid SourceDocumentId { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Adds recognized revenue and settles the balance.</summary>
    /// <param name="amount">The amount recognized.</param>
    public void Recognize(decimal amount)
    {
        RecognizedRevenueToDate = SubscriptionMoney.Round2(RecognizedRevenueToDate + amount);
        DeferredRevenueBalance = SubscriptionMoney.Round2(AllocatedTransactionPrice - RecognizedRevenueToDate);
        Status = DeferredRevenueBalance == 0m ? Satisfied : InProgress;
    }
}

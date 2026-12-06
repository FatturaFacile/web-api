// <copyright file="CustomerCreditProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The credit standing of a customer (table "customer_credit_profiles"): the legacy credit limit and the figures of the last
/// evaluation (open receivables, committed orders, overdue amounts, status, hold).
/// </summary>
/// <param name="customerId">The customer (a contact).</param>
public sealed class CustomerCreditProfile(Guid customerId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>
    /// Gets the credit limit; zero means no limit.
    /// </summary>
    public decimal CreditLimit { get; private set; }

    /// <summary>
    /// Gets the open receivables at the last evaluation.
    /// </summary>
    public decimal UsedCredit { get; private set; }

    /// <summary>
    /// Gets the value of the committed, not yet invoiced orders at the last evaluation.
    /// </summary>
    public decimal PendingOrdersAmount { get; private set; }

    /// <summary>
    /// Gets the total exposure at the last evaluation.
    /// </summary>
    public decimal TotalExposure { get; private set; }

    /// <summary>
    /// Gets the overdue amount at the last evaluation.
    /// </summary>
    public decimal OverdueAmount { get; private set; }

    /// <summary>
    /// Gets the number of overdue invoices at the last evaluation.
    /// </summary>
    public int OverdueInvoicesCount { get; private set; }

    /// <summary>
    /// Gets the days of the oldest overdue invoice at the last evaluation.
    /// </summary>
    public int MaxOverdueDays { get; private set; }

    /// <summary>
    /// Gets the credit standing, one of <see cref="CreditStatuses"/>.
    /// </summary>
    public string CreditStatus { get; private set; } = CreditStatuses.Good;

    /// <summary>
    /// Gets the risk rating, one of <see cref="CreditStatuses"/>.
    /// </summary>
    public string RiskRating { get; private set; } = CreditStatuses.RiskLow;

    /// <summary>
    /// Gets a value indicating whether the customer is on credit hold.
    /// </summary>
    public bool IsCreditHold { get; private set; }

    /// <summary>
    /// Gets the reason of the hold.
    /// </summary>
    public string? HoldReason { get; private set; }

    /// <summary>
    /// Gets when the profile was last evaluated.
    /// </summary>
    public DateTime? LastEvaluatedAt { get; private set; }

    /// <summary>
    /// Gets the user who last changed the limit.
    /// </summary>
    public Guid? EvaluatedBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the credit limit.
    /// </summary>
    /// <param name="limit">The limit (zero or more).</param>
    /// <param name="evaluatedBy">The user who changed it.</param>
    public void SetLimit(decimal limit, Guid? evaluatedBy)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        CreditLimit = limit;
        EvaluatedBy = evaluatedBy;
    }

    /// <summary>
    /// Stores the figures and the verdict of an evaluation.
    /// </summary>
    /// <param name="evaluation">The evaluation.</param>
    /// <param name="at">When it was done.</param>
    public void ApplyEvaluation(CreditEvaluation evaluation, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(evaluation);
        UsedCredit = evaluation.UsedCredit;
        PendingOrdersAmount = evaluation.PendingOrders;
        TotalExposure = evaluation.TotalExposure;
        OverdueAmount = evaluation.OverdueAmount;
        OverdueInvoicesCount = evaluation.OverdueCount;
        MaxOverdueDays = evaluation.MaxOverdueDays;
        CreditStatus = evaluation.Status;
        RiskRating = evaluation.Risk;
        IsCreditHold = evaluation.Hold;
        HoldReason = evaluation.HoldReason;
        LastEvaluatedAt = at;
    }

    /// <summary>
    /// Puts the customer on credit hold or releases it, without touching the figures.
    /// </summary>
    /// <param name="hold">Whether the customer is on hold.</param>
    /// <param name="reason">The reason of the hold.</param>
    public void SetHold(bool hold, string? reason)
    {
        IsCreditHold = hold;
        HoldReason = hold ? reason : null;
    }
}

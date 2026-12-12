// <copyright file="BankReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The reconciliation of a bank statement with the books, table "bank_reconciliations" (Laravel "BankReconciliation"): the balance the bank
/// states, the balance of the books and their difference, until a second person approves it.
/// </summary>
public sealed class BankReconciliation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a reconciliation that is being worked on.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The status of a reconciliation whose statement lines are all matched.</summary>
    public const string Completed = "completed";

    /// <summary>The status of an approved reconciliation.</summary>
    public const string Approved = "approved";

    /// <summary>The longest reconciliation number.</summary>
    public const int NumberMaxLength = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="BankReconciliation"/> class, in progress.
    /// </summary>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="reconciliationNumber">The number of the reconciliation.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    /// <param name="bankStatementBalance">The balance the bank states.</param>
    /// <param name="glBookBalance">The balance of the books.</param>
    public BankReconciliation(Guid bankAccountId, string reconciliationNumber, DateOnly periodStart, DateOnly periodEnd, decimal bankStatementBalance, decimal glBookBalance)
    {
        BankAccountId = bankAccountId;
        ReconciliationNumber = CatalogText.Required(reconciliationNumber, NumberMaxLength, nameof(reconciliationNumber));
        PeriodStartDate = periodStart;
        PeriodEndDate = periodEnd;
        BankStatementBalance = bankStatementBalance;
        GlBookBalance = glBookBalance;
        DifferenceAmount = bankStatementBalance - glBookBalance;
        Status = InProgress;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BankReconciliation"/> class for the persistence layer.
    /// </summary>
    private BankReconciliation()
    {
        ReconciliationNumber = string.Empty;
        Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the bank account.</summary>
    public Guid BankAccountId { get; }

    /// <summary>Gets the number of the reconciliation.</summary>
    public string ReconciliationNumber { get; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStartDate { get; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEndDate { get; }

    /// <summary>Gets the balance the bank states.</summary>
    public decimal BankStatementBalance { get; }

    /// <summary>Gets the balance of the books.</summary>
    public decimal GlBookBalance { get; }

    /// <summary>Gets the difference between the two balances.</summary>
    public decimal DifferenceAmount { get; private set; }

    /// <summary>Gets the status: in progress, completed or approved.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the user who approved the reconciliation.</summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>Gets when the reconciliation was approved.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Completes the reconciliation: every line of the statement is matched, so nothing is left to explain.
    /// </summary>
    public void Complete()
    {
        Status = Completed;
        DifferenceAmount = 0m;
    }

    /// <summary>
    /// Approves the reconciliation.
    /// </summary>
    /// <param name="approver">The user who approves it.</param>
    /// <param name="at">When it is approved.</param>
    public void Approve(Guid approver, DateTime at)
    {
        Status = Approved;
        ApprovedBy = approver;
        ApprovedAt = at;
    }
}

// <copyright file="SubscriptionBillingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A billing run of the subscriptions of the company (table "sub_billing_runs", Laravel "SubscriptionBillingRun"): the subscriptions evaluated,
/// the invoices created and the errors that stopped some of them.
/// </summary>
public sealed class SubscriptionBillingRun : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The status of a run in progress.</summary>
    public const string Processing = "processing";

    /// <summary>The status of a run that billed everything.</summary>
    public const string Completed = "completed";

    /// <summary>The status of a run where some subscriptions failed.</summary>
    public const string CompletedWithErrors = "completed_with_errors";

    /// <summary>The status of a run where every billed subscription failed.</summary>
    public const string Failed = "failed";

    /// <summary>
    /// Initializes a new instance of the <see cref="SubscriptionBillingRun"/> class, in progress.
    /// </summary>
    /// <param name="runNumber">The number, "RUN-yyyyMMdd-" and a random suffix.</param>
    /// <param name="periodStart">The run day.</param>
    /// <param name="periodEnd">The run day plus the lookahead.</param>
    /// <param name="executionDate">The day the run was made.</param>
    /// <param name="executedBy">The user who ran it.</param>
    public SubscriptionBillingRun(string runNumber, DateOnly periodStart, DateOnly periodEnd, DateOnly executionDate, Guid? executedBy)
    {
        ArgumentNullException.ThrowIfNull(runNumber);
        RunNumber = runNumber;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        ExecutionDate = executionDate;
        ExecutedBy = executedBy;
        Status = Processing;
        TotalInvoicedAmount = 0m;
    }

    /// <summary>Initializes a new instance of the <see cref="SubscriptionBillingRun"/> class for the persistence layer.</summary>
    private SubscriptionBillingRun()
    {
        RunNumber = string.Empty;
        Status = Processing;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the number.</summary>
    public string RunNumber { get; }

    /// <summary>Gets the run day.</summary>
    public DateOnly PeriodStart { get; }

    /// <summary>Gets the run day plus the lookahead.</summary>
    public DateOnly PeriodEnd { get; }

    /// <summary>Gets the day the run was made.</summary>
    public DateOnly ExecutionDate { get; }

    /// <summary>Gets the user who ran it.</summary>
    public Guid? ExecutedBy { get; }

    /// <summary>Gets the subscriptions evaluated.</summary>
    public int TotalSubscriptionsEvaluated { get; private set; }

    /// <summary>Gets the periods invoiced.</summary>
    public int SuccessfulInvoicesCount { get; private set; }

    /// <summary>Gets the subscriptions whose billing failed.</summary>
    public int FailedInvoicesCount { get; private set; }

    /// <summary>Gets the gross amount invoiced.</summary>
    public decimal TotalInvoicedAmount { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the errors, as a JSON array, or <see langword="null"/>.</summary>
    public string? ErrorsLog { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Closes the run with its outcome.</summary>
    /// <param name="evaluated">The subscriptions evaluated.</param>
    /// <param name="invoiced">The periods invoiced.</param>
    /// <param name="failed">The subscriptions whose billing failed.</param>
    /// <param name="amount">The gross amount invoiced.</param>
    /// <param name="errorsLog">The errors, as a JSON array, or <see langword="null"/> when there are none.</param>
    public void Complete(int evaluated, int invoiced, int failed, decimal amount, string? errorsLog)
    {
        TotalSubscriptionsEvaluated = evaluated;
        SuccessfulInvoicesCount = invoiced;
        FailedInvoicesCount = failed;
        TotalInvoicedAmount = SubscriptionMoney.Round2(amount);
        Status = Completed;
        if (failed > 0)
        {
            Status = invoiced == 0 ? Failed : CompletedWithErrors;
        }

        ErrorsLog = errorsLog;
    }
}

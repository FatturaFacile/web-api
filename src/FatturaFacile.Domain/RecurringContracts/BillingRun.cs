// <copyright file="BillingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// One run that invoiced the recurring contracts that were due (table "recurring_billing_runs"). Its items, one per contract,
/// are separate rows.
/// </summary>
/// <param name="runType">How the run started, see <see cref="BillingRunTypes"/>.</param>
/// <param name="targetDate">The day up to which contracts were due.</param>
/// <param name="startedAt">When the run started.</param>
public sealed class BillingRun(string runType, DateOnly targetDate, DateTime startedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets how the run started.</summary>
    public string RunType { get; } = runType;

    /// <summary>Gets the day up to which contracts were due.</summary>
    public DateOnly TargetDate { get; } = targetDate;

    /// <summary>Gets the state of the run, see <see cref="BillingRunStatuses"/>.</summary>
    public string Status { get; private set; } = BillingRunStatuses.Running;

    /// <summary>Gets how many contracts the run looked at.</summary>
    public int ContractsProcessed { get; private set; }

    /// <summary>Gets how many invoices the run generated.</summary>
    public int InvoicesGenerated { get; private set; }

    /// <summary>Gets the gross total of the invoices the run generated.</summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>Gets when the run started.</summary>
    public DateTime StartedAt { get; } = startedAt;

    /// <summary>Gets when the run finished.</summary>
    public DateTime? FinishedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Closes the run with its outcome.</summary>
    /// <param name="status">The final state.</param>
    /// <param name="contractsProcessed">The contracts looked at.</param>
    /// <param name="invoicesGenerated">The invoices generated.</param>
    /// <param name="totalAmount">The gross total of the invoices.</param>
    /// <param name="finishedAt">When the run finished.</param>
    public void Finish(string status, int contractsProcessed, int invoicesGenerated, decimal totalAmount, DateTime finishedAt)
    {
        Status = status;
        ContractsProcessed = contractsProcessed;
        InvoicesGenerated = invoicesGenerated;
        TotalAmount = totalAmount;
        FinishedAt = finishedAt;
    }
}

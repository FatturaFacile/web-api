// <copyright file="PayrollRunRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A monthly payroll run of the payroll module; a closed run ("Final") feeds the certificates and the statements. The routes that calculate and close runs arrive with the later payroll slices.</summary>
public sealed class PayrollRunRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1-12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the status (see <see cref="PayrollRunStatuses"/>).</summary>
    public string Status { get; set; } = PayrollRunStatuses.Draft;

    /// <summary>Gets or sets the currency of the run.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the country of the run.</summary>
    public string Country { get; set; } = "CH";

    /// <summary>Gets or sets the day the salaries are paid.</summary>
    public DateOnly? PaymentDate { get; set; }

    /// <summary>Gets or sets when the payslips were calculated.</summary>
    public DateTime? CalculatedAt { get; set; }

    /// <summary>Gets or sets when the run was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the user who approved the run.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the run was closed.</summary>
    public DateTime? FinalizedAt { get; set; }

    /// <summary>Gets or sets the user who closed the run.</summary>
    public Guid? FinalizedBy { get; set; }

    /// <summary>Gets or sets when the run was reopened the last time.</summary>
    public DateTime? ReopenedAt { get; set; }

    /// <summary>Gets or sets the user who reopened the run the last time.</summary>
    public Guid? ReopenedBy { get; set; }

    /// <summary>Gets or sets the reason of the last reopening.</summary>
    public string? ReopenReason { get; set; }

    /// <summary>Gets or sets how many times the run was reopened.</summary>
    public int ReopenCount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

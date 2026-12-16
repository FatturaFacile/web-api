// <copyright file="LeaseScheduleLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaseAccounting;

/// <summary>One month of the schedule of a lease (Laravel "lease_schedule_lines").</summary>
public sealed class LeaseScheduleLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the lease.</summary>
    public Guid LeaseContractId { get; set; }

    /// <summary>Gets or sets the version that produced the row.</summary>
    public Guid ScheduleVersionId { get; set; }

    /// <summary>Gets or sets the month number from commencement.</summary>
    public int PeriodNumber { get; set; }

    /// <summary>Gets or sets the first day of the month.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the month.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the liability at the start.</summary>
    public decimal OpeningLiability { get; set; }

    /// <summary>Gets or sets the payment of the month.</summary>
    public decimal Payment { get; set; }

    /// <summary>Gets or sets the interest of the month.</summary>
    public decimal Interest { get; set; }

    /// <summary>Gets or sets the principal repaid.</summary>
    public decimal Principal { get; set; }

    /// <summary>Gets or sets the liability at the end.</summary>
    public decimal ClosingLiability { get; set; }

    /// <summary>Gets or sets the asset at the start.</summary>
    public decimal RouOpening { get; set; }

    /// <summary>Gets or sets the depreciation of the month.</summary>
    public decimal Depreciation { get; set; }

    /// <summary>Gets or sets the asset at the end.</summary>
    public decimal RouClosing { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = LeaseCatalog.Scheduled;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

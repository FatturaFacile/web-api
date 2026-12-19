// <copyright file="PayrollFrontierWorkLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>Where an employee worked on a day: the ledger behind the teleworking ratio, the border return attestation and the cantonal financial compensation. One row per employee and day.</summary>
public sealed class PayrollFrontierWorkLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the location (see <see cref="PayrollFrontierWorkLocations"/>).</summary>
    public string Location { get; set; } = PayrollFrontierWorkLocations.SwissOffice;

    /// <summary>Gets or sets the part of the day worked there.</summary>
    public decimal DayFraction { get; set; } = 1m;

    /// <summary>Gets or sets how the day was recorded (see <see cref="PayrollFrontierSources"/>).</summary>
    public string Source { get; set; } = PayrollFrontierSources.Manual;

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

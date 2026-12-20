// <copyright file="PayrollSwissdecTransmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The record of a salary declaration handed over for the transmission to the Swissdec channel.</summary>
public sealed class PayrollSwissdecTransmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a declaration that is only recorded: no certified Swissdec connection exists yet.</summary>
    public const string Recorded = "recorded";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year of the declaration.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the version of the declaration.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference of the receipt.</summary>
    public string DeclarationId { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Recorded;

    /// <summary>Gets or sets when the declaration was received.</summary>
    public DateTime ReceivedAt { get; set; }

    /// <summary>Gets or sets the number of employees of the declaration.</summary>
    public int EmployeeCount { get; set; }

    /// <summary>Gets or sets the total gross salary of the declaration.</summary>
    public decimal TotalGrossSalary { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

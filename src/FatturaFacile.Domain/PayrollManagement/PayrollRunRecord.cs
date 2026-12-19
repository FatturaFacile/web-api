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

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

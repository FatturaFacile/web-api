// <copyright file="PayrollCollectiveAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A collective labour agreement of a company, or a shared one (no company) every company can use.</summary>
public sealed class PayrollCollectiveAgreement : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique inside the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the contractual weekly hours.</summary>
    public decimal WeeklyHours { get; set; } = 40m;

    /// <summary>Gets or sets the number of monthly installments (12 to 14).</summary>
    public int Installments { get; set; } = 13;

    /// <summary>Gets or sets the month the fourteenth installment is paid in.</summary>
    public int FourteenthMonth { get; set; } = 7;

    /// <summary>Gets or sets the employer social security rate in percent.</summary>
    public decimal? EmployerInpsRatePercent { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

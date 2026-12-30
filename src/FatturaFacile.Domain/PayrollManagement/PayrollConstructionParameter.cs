// <copyright file="PayrollConstructionParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The annual hours model of a construction agreement, valid from a date.</summary>
public sealed class PayrollConstructionParameter : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>The annual hours used when no parameters are stored.</summary>
    public const decimal DefaultAnnualHours = 2112m;

    /// <summary>The first month of the accounting year used when no parameters are stored.</summary>
    public const int DefaultStartMonth = 1;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code of the collective agreement.</summary>
    public string AgreementCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the annual hours.</summary>
    public decimal AnnualHours { get; set; } = DefaultAnnualHours;

    /// <summary>Gets or sets the first month of the accounting year.</summary>
    public int AccountingYearStartMonth { get; set; } = DefaultStartMonth;

    /// <summary>Gets or sets the minimum wages as JSON.</summary>
    public string MinimumWages { get; set; } = "{}";

    /// <summary>Gets or sets the source of the figures.</summary>
    public string? Source { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

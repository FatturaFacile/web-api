// <copyright file="PayrollEmployeeProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The payroll profile of an employee: residence, work canton, Swiss permit, withholding code and the cross-border (IT-CH) frontier fields.</summary>
public sealed class PayrollEmployeeProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the country of residence (ISO 3166-1 alpha-2).</summary>
    public string ResidenceCountry { get; set; } = "CH";

    /// <summary>Gets or sets the Swiss canton of work.</summary>
    public string? WorkCanton { get; set; }

    /// <summary>Gets or sets the withholding tax code (tariff letter first).</summary>
    public string? WithholdingTaxCode { get; set; }

    /// <summary>Gets or sets the Swiss permit type.</summary>
    public string? SwissPermitType { get; set; }

    /// <summary>Gets or sets the day the Swiss permit expires.</summary>
    public DateOnly? SwissPermitValidUntil { get; set; }

    /// <summary>Gets or sets the stored frontier regime (see <see cref="PayrollFrontierRegimes"/>).</summary>
    public string? FrontierRegime { get; set; }

    /// <summary>Gets or sets the day the frontier status starts.</summary>
    public DateOnly? FrontierStatusValidFrom { get; set; }

    /// <summary>Gets or sets the day the continuous employment starts.</summary>
    public DateOnly? FrontierContinuousSince { get; set; }

    /// <summary>Gets or sets a value indicating whether the employment was interrupted.</summary>
    public bool FrontierEmploymentInterrupted { get; set; }

    /// <summary>Gets or sets the ISTAT code of the municipality of residence.</summary>
    public string? FrontierMunicipalityIstat { get; set; }

    /// <summary>Gets or sets a value indicating whether the municipality is in the 20 km zone, when known.</summary>
    public bool? FrontierCommuneInZone { get; set; }

    /// <summary>Gets or sets a value indicating whether the worker returns home every day.</summary>
    public bool FrontierReturnsDaily { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the Swiss share (80 %) was already applied to the tax basis.</summary>
    public bool FrontierApply80PercentBasis { get; set; }

    /// <summary>Gets or sets the hourly wage of an employee paid by the hour (construction).</summary>
    public decimal? HourlyWage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

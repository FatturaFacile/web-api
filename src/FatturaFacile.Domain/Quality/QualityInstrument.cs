// <copyright file="QualityInstrument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A measuring instrument under calibration control.</summary>
public sealed class QualityInstrument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the serial number.</summary>
    public string? SerialNumber { get; set; }

    /// <summary>Gets or sets the manufacturer.</summary>
    public string? Manufacturer { get; set; }

    /// <summary>Gets or sets the location.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets the lower end of the measuring range.</summary>
    public decimal? RangeMin { get; set; }

    /// <summary>Gets or sets the upper end of the measuring range.</summary>
    public decimal? RangeMax { get; set; }

    /// <summary>Gets or sets the tolerance of the measurement error.</summary>
    public decimal? Tolerance { get; set; }

    /// <summary>Gets or sets the days between two calibrations.</summary>
    public int CalibrationIntervalDays { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.ActiveStatus;

    /// <summary>Gets or sets the day of the latest calibration.</summary>
    public DateOnly? LastCalibratedOn { get; set; }

    /// <summary>Gets or sets the day the next calibration is due.</summary>
    public DateOnly? NextDueOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

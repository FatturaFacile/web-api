// <copyright file="QualityCalibration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>One calibration of an instrument with its certificate and result.</summary>
public sealed class QualityCalibration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the instrument.</summary>
    public Guid InstrumentId { get; set; }

    /// <summary>Gets or sets the day of the calibration.</summary>
    public DateOnly CalibratedOn { get; set; }

    /// <summary>Gets or sets the day the next calibration is due.</summary>
    public DateOnly NextDueOn { get; set; }

    /// <summary>Gets or sets the result.</summary>
    public string Result { get; set; } = string.Empty;

    /// <summary>Gets or sets the error found before any adjustment.</summary>
    public decimal? AsFoundError { get; set; }

    /// <summary>Gets or sets the error left after the calibration.</summary>
    public decimal? AsLeftError { get; set; }

    /// <summary>Gets or sets the laboratory.</summary>
    public string? Laboratory { get; set; }

    /// <summary>Gets or sets the expanded measurement uncertainty.</summary>
    public decimal? ExpandedUncertainty { get; set; }

    /// <summary>Gets or sets the coverage factor of the uncertainty.</summary>
    public decimal? CoverageFactor { get; set; }

    /// <summary>Gets or sets the reference standard used.</summary>
    public string? ReferenceStandard { get; set; }

    /// <summary>Gets or sets the traceability reference.</summary>
    public string? TraceabilityReference { get; set; }

    /// <summary>Gets or sets the conformity decision rule.</summary>
    public string? DecisionRule { get; set; }

    /// <summary>Gets or sets the certificate number.</summary>
    public string? CertificateNumber { get; set; }

    /// <summary>Gets or sets who recorded the calibration.</summary>
    public Guid? PerformedBy { get; set; }

    /// <summary>Gets or sets the non-conformity raised by an out of tolerance result.</summary>
    public Guid? NonconformityId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

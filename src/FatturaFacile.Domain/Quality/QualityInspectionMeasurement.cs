// <copyright file="QualityInspectionMeasurement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>The outcome of one parameter on one sampled unit.</summary>
public sealed class QualityInspectionMeasurement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the inspection.</summary>
    public Guid InspectionId { get; set; }

    /// <summary>Gets or sets the parameter.</summary>
    public Guid ParameterId { get; set; }

    /// <summary>Gets or sets the sampled unit, from 1.</summary>
    public int SampleIndex { get; set; }

    /// <summary>Gets or sets the measured value.</summary>
    public decimal? MeasuredValue { get; set; }

    /// <summary>Gets or sets a value indicating whether the check passed.</summary>
    public bool? Passed { get; set; }

    /// <summary>Gets or sets a note.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets the storage key of the attached file.</summary>
    public string? AttachmentPath { get; set; }

    /// <summary>Gets or sets the original name of the attached file.</summary>
    public string? AttachmentName { get; set; }

    /// <summary>Gets or sets the content type of the attached file.</summary>
    public string? AttachmentMime { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

// <copyright file="AdrEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DangerousGoods.Calculation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The ADR evaluation of a load.</summary>
public sealed record AdrEvaluationDto
{
    /// <summary>Gets the Language value.</summary>
    public string Language { get; init; } = string.Empty;

    /// <summary>Gets the Points value.</summary>
    public AdrPointsDto Points { get; init; } = new();

    /// <summary>Gets the MixedLoading value.</summary>
    public AdrMixedLoadingDto MixedLoading { get; init; } = new(HasProhibited: false, HasConditional: false, []);

    /// <summary>Gets the Driver value.</summary>
    public AdrDriverCheckDto Driver { get; init; } = new(Checked: false, Valid: null, CertificateId: null);

    /// <summary>Gets the Vehicle value.</summary>
    public AdrVehicleCheckDto Vehicle { get; init; } = new(Checked: false, Valid: null, VehicleProfileId: null);

    /// <summary>Gets the Lines value.</summary>
    public IReadOnlyList<AdrEvaluationLineDto> Lines { get; init; } = [];

    /// <summary>Gets the Statements value.</summary>
    public IReadOnlyList<string> Statements { get; init; } = [];

    /// <summary>Gets the Requirements value.</summary>
    public IReadOnlyList<AdrRequirementDto> Requirements { get; init; } = [];

    /// <summary>Gets the Warnings value.</summary>
    public IReadOnlyList<AdrWarningDto> Warnings { get; init; } = [];

    /// <summary>Gets a value indicating whether the Blocked value.</summary>
    public bool Blocked { get; init; }

    /// <summary>Gets a value indicating whether the HasDangerousGoods value.</summary>
    public bool HasDangerousGoods { get; init; }
}

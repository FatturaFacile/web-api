// <copyright file="DmsCaptureInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>What the scanner of a device did to the picture before sending it.</summary>
public sealed record DmsCaptureInput
{
    /// <summary>Gets the rotation applied, in degrees: 0, 90, 180 or 270.</summary>
    public int? Rotation { get; init; }

    /// <summary>Gets the deskew angle applied, between -45 and 45 degrees.</summary>
    public decimal? DeskewAngle { get; init; }

    /// <summary>Gets a value indicating whether the picture was enhanced automatically.</summary>
    public bool? AutoEnhance { get; init; }

    /// <summary>Gets a value indicating whether the device already corrected the picture.</summary>
    public bool? ClientCorrected { get; init; }

    /// <summary>Gets the four corners of the page.</summary>
    public IReadOnlyList<DmsCaptureCorner>? Corners { get; init; }

    /// <summary>Gets the name of the device.</summary>
    public string? Device { get; init; }

    /// <summary>Gets the version of the app.</summary>
    public string? AppVersion { get; init; }

    /// <summary>Gets when the picture was taken.</summary>
    public DateTime? CapturedAt { get; init; }
}

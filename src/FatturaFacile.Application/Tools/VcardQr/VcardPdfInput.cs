// <copyright file="VcardPdfInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>A business card to print.</summary>
public sealed class VcardPdfInput
{
    /// <summary>Gets the card.</summary>
    public VcardInput? Card { get; init; }

    /// <summary>Gets the format, see <see cref="VcardCardFormats"/>; a sheet when omitted.</summary>
    public string? Format { get; init; }

    /// <summary>Gets a value indicating whether the card carries the QR code; it does when omitted.</summary>
    public bool? IncludeQr { get; init; }

    /// <summary>Gets the logo as a "data:image/jpeg;base64," address, or nothing.</summary>
    public string? Logo { get; init; }
}

// <copyright file="VerifiedScanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Decoding;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The answer of a verification.
/// </summary>
/// <param name="Accepted">Whether the scan is accepted.</param>
/// <param name="Feedback">The feedback.</param>
/// <param name="Data">The data of the step.</param>
/// <param name="Decoded">The decoded scan.</param>
/// <param name="Resolution">The records.</param>
public sealed record VerifiedScanDto(
    bool Accepted,
    ScanFeedbackDto Feedback,
    IReadOnlyDictionary<string, object?> Data,
    DecodedScan Decoded,
    ScanResolution Resolution);

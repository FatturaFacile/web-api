// <copyright file="ResolvedScanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Decoding;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// A decoded and resolved scan.
/// </summary>
/// <param name="Decoded">The decoded scan.</param>
/// <param name="Resolution">The records.</param>
/// <param name="Feedback">The feedback.</param>
public sealed record ResolvedScanDto(DecodedScan Decoded, ScanResolution Resolution, ScanFeedbackDto Feedback);

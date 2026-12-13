// <copyright file="ScanReferenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The fixed values a scanning app needs.
/// </summary>
/// <param name="Drivers">The drivers.</param>
/// <param name="Symbologies">The symbologies.</param>
/// <param name="DefaultSymbologies">The ones enabled by default.</param>
/// <param name="FeedbackDefaults">The default feedback.</param>
/// <param name="NearExpiryDays">The expiry warning window.</param>
/// <param name="HeartbeatStaleMinutes">When a device counts as offline.</param>
/// <param name="ApplicationIdentifiers">The GS1 identifiers.</param>
public sealed record ScanReferenceDto(
    IReadOnlyList<ScanDriverReferenceDto> Drivers,
    IReadOnlyList<string> Symbologies,
    IReadOnlyList<string> DefaultSymbologies,
    JsonObject FeedbackDefaults,
    int NearExpiryDays,
    int HeartbeatStaleMinutes,
    IReadOnlyList<ScanIdentifierDto> ApplicationIdentifiers);

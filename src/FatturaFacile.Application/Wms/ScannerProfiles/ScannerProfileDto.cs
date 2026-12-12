// <copyright file="ScannerProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// A scanner hardware profile (Laravel "ScannerProfileResource").
/// </summary>
/// <param name="Id">The profile.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="VendorDriver">The vendor driver.</param>
/// <param name="Description">The description.</param>
/// <param name="Config">The intent and SDK settings.</param>
/// <param name="Symbologies">The enabled symbologies.</param>
/// <param name="FeedbackRules">The feedback rules per signal.</param>
/// <param name="Wedge">The keyboard wedge settings.</param>
/// <param name="ConflictPolicy">The offline conflict policy of the profile.</param>
/// <param name="IsDefault">Whether new devices of the driver get this profile.</param>
/// <param name="IsActive">Whether the profile is usable.</param>
/// <param name="DevicesCount">How many devices use the profile.</param>
/// <param name="CreatedAt">When the profile was created.</param>
public sealed record ScannerProfileDto(
    Guid Id,
    string Code,
    string Name,
    string VendorDriver,
    string? Description,
    JsonNode Config,
    IReadOnlyList<string> Symbologies,
    JsonNode FeedbackRules,
    JsonNode Wedge,
    string? ConflictPolicy,
    bool IsDefault,
    bool IsActive,
    int DevicesCount,
    DateTime? CreatedAt);

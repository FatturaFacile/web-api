// <copyright file="CompliancePackageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>A signed inspection package.</summary>
/// <param name="Filename">The suggested file name.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Regulation">The regulation.</param>
/// <param name="Manifest">The signed manifest.</param>
/// <param name="Files">The files by name.</param>
public sealed record CompliancePackageDto(
    string Filename,
    string Jurisdiction,
    string Regulation,
    System.Text.Json.JsonElement Manifest,
    IReadOnlyDictionary<string, string> Files);

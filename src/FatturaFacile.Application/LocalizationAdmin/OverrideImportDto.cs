// <copyright file="OverrideImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The report of an import of company texts.</summary>
/// <param name="DryRun">Whether nothing was written.</param>
/// <param name="Summary">The counts.</param>
/// <param name="Valid">The valid rows.</param>
/// <param name="Warnings">The rows touching fiscal labels.</param>
/// <param name="Rejected">The refused rows.</param>
/// <param name="Bundles">The new bundle versions.</param>
public sealed record OverrideImportDto(
    bool DryRun,
    OverrideImportSummaryDto Summary,
    IReadOnlyList<OverrideVerdict> Valid,
    IReadOnlyList<OverrideVerdict> Warnings,
    IReadOnlyList<OverrideVerdict> Rejected,
    IReadOnlyDictionary<string, OverrideBundleDto> Bundles);

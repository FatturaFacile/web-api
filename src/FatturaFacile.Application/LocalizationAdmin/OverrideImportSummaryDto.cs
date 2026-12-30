// <copyright file="OverrideImportSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The counts of an import.</summary>
/// <param name="Total">The distinct rows.</param>
/// <param name="Valid">The valid rows.</param>
/// <param name="Warnings">The rows touching fiscal labels.</param>
/// <param name="Rejected">The refused rows.</param>
/// <param name="Applied">The rows written or reset.</param>
public sealed record OverrideImportSummaryDto(int Total, int Valid, int Warnings, int Rejected, int Applied);

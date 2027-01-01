// <copyright file="ComplianceSupplierSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The compliance of one supplier in the list.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CompanyName">The company.</param>
/// <param name="Country">The country.</param>
/// <param name="OnboardingStatus">The onboarding status.</param>
/// <param name="IsBlocked">Whether it is blocked.</param>
/// <param name="BlockingIssues">The documents that block.</param>
/// <param name="CompletenessPercent">The completeness.</param>
/// <param name="WarningCount">Open points that do not block.</param>
/// <param name="HasActiveOverride">Whether an override applies.</param>
public sealed record ComplianceSupplierSummaryDto(Guid SupplierId, string CompanyName, string Country, string OnboardingStatus, bool IsBlocked, IReadOnlyList<BlockingIssueDto> BlockingIssues, string? CompletenessPercent, int WarningCount, bool HasActiveOverride);

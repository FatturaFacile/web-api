// <copyright file="ComplianceSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The state of a dossier in numbers.</summary>
/// <param name="IsBlocked">Whether orders and payments are blocked.</param>
/// <param name="BlockingIssues">The documents that block.</param>
/// <param name="CompletenessPercent">Approved required documents over required ones, two decimals.</param>
/// <param name="RequiredCount">Required documents.</param>
/// <param name="ApprovedCount">Approved required documents.</param>
/// <param name="WarningCount">Open points that do not block.</param>
public sealed record ComplianceSummaryDto(bool IsBlocked, IReadOnlyList<BlockingIssueDto> BlockingIssues, string? CompletenessPercent, int RequiredCount, int ApprovedCount, int WarningCount);

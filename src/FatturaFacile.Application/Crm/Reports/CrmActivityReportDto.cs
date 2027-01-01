// <copyright file="CrmActivityReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The activities of a period.</summary>
/// <param name="Total">The activities.</param>
/// <param name="Completed">The completed ones.</param>
/// <param name="Overdue">The open ones past their date.</param>
/// <param name="CompletionRate">The completed share in percent.</param>
/// <param name="ByStatus">The activities per state.</param>
/// <param name="ByType">The activities per type.</param>
/// <param name="ByAssignee">The assignees.</param>
public sealed record CrmActivityReportDto(
    int Total,
    int Completed,
    int Overdue,
    decimal CompletionRate,
    IReadOnlyDictionary<string, int> ByStatus,
    IReadOnlyDictionary<string, int> ByType,
    IReadOnlyList<CrmAssigneeActivityDto> ByAssignee);

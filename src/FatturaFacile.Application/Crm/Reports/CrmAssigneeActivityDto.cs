// <copyright file="CrmAssigneeActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The activities of an assignee.</summary>
/// <param name="AssignedUserId">The assignee.</param>
/// <param name="AssigneeName">The name.</param>
/// <param name="Total">The activities.</param>
/// <param name="Completed">The completed ones.</param>
/// <param name="Overdue">The open ones past their date.</param>
public sealed record CrmAssigneeActivityDto(Guid? AssignedUserId, string? AssigneeName, int Total, int Completed, int Overdue);

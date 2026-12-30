// <copyright file="WorkflowSlaApproverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>The waiting time of one approver.</summary>
/// <param name="ApproverId">The member.</param>
/// <param name="ApproverName">The name.</param>
/// <param name="Steps">The steps.</param>
/// <param name="Overdue">The open steps past their limit.</param>
/// <param name="Open">The open steps.</param>
/// <param name="AvgHoursToDecide">The average hours to decide.</param>
public sealed record WorkflowSlaApproverDto(Guid ApproverId, string ApproverName, int Steps, int Overdue, int Open, decimal? AvgHoursToDecide);

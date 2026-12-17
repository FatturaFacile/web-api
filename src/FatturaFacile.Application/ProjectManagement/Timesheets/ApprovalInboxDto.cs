// <copyright file="ApprovalInboxDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>What waits for the decision of the caller.</summary>
public sealed record ApprovalInboxDto
{
    /// <summary>Gets the entries of the projects.</summary>
    public ProjectManagerQueueDto Pm { get; init; } = new();

    /// <summary>Gets the weeks of the reports.</summary>
    public LineManagerQueueDto LineManager { get; init; } = new();
}

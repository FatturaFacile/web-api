// <copyright file="ClosureIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>A blocker or a warning of the closure of a project.</summary>
public sealed record ClosureIssueDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the message.</summary>
    public string Message { get; init; } = string.Empty;
}

// <copyright file="ApprovedCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>How many items were approved.</summary>
public sealed record ApprovedCountDto
{
    /// <summary>Gets the number approved.</summary>
    public int Approved { get; init; }
}

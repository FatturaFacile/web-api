// <copyright file="WipRunOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>A valuation run that a request produced or found.</summary>
public sealed record WipRunOutcomeDto : WipRunDto
{
    /// <summary>Gets a value indicating whether the run existed already (nothing was booked again).</summary>
    public bool Replayed { get; init; }
}

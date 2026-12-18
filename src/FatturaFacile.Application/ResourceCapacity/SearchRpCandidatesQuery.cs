// <copyright file="SearchRpCandidatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Ranks the employees that fit the skills (proficiency 1 to 5) and the net residual availability a role needs over a window.
/// </summary>
public sealed record SearchRpCandidatesQuery : IQuery<IReadOnlyList<RpCandidateDto>>
{
    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the hours needed on every working day, above 0 and up to 24.</summary>
    public Optional<decimal?> AllocatedHoursPerDay { get; init; }

    /// <summary>Gets the skill requirements, at most 20; the list must be sent, it may be empty.</summary>
    public Optional<IReadOnlyList<RpRequirementInput>?> Requirements { get; init; }

    /// <summary>Gets the project the role is for.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the work breakdown node the role is for.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }

    /// <summary>Gets the department to search in.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets a value indicating whether the safety certificates of the skills count, true when absent.</summary>
    public Optional<bool?> RequireValidCertificates { get; init; }

    /// <summary>Gets a value indicating whether employees that do not fit are listed too, false when absent.</summary>
    public Optional<bool?> IncludeIneligible { get; init; }

    /// <summary>Gets the most candidates returned, from 1 to 50, 10 when absent.</summary>
    public Optional<int?> Limit { get; init; }
}

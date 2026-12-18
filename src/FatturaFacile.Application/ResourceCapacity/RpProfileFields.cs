// <copyright file="RpProfileFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The sent fields of a skill profile.</summary>
public abstract record RpProfileFields
{
    /// <summary>Gets the employee, only sent on creation.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the skill, only sent on creation.</summary>
    public Optional<Guid?> SkillId { get; init; }

    /// <summary>Gets the level.</summary>
    public Optional<int?> ProficiencyLevel { get; init; }

    /// <summary>Gets the last valid day.</summary>
    public Optional<DateOnly?> ValidUntilDate { get; init; }
}

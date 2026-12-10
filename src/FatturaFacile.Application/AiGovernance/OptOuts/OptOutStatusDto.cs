// <copyright file="OptOutStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Whether a subject objected to the AI processing and the objection in force.
/// </summary>
/// <param name="OptedOut">Whether an objection is in force.</param>
/// <param name="OptOut">The objection in force.</param>
public sealed record OptOutStatusDto(bool OptedOut, OptOutDto? OptOut)
{
    /// <summary>Builds the answer from the active objection of a subject.</summary>
    /// <param name="active">The objection in force, or null.</param>
    /// <returns>The answer.</returns>
    public static OptOutStatusDto From(AiOptOut? active) => new(active is not null, active is null ? null : OptOutDto.From(active));
}

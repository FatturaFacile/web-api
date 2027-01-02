// <copyright file="CrmAutomationSequenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>A sequence with its ordered steps.</summary>
/// <param name="Id">The id.</param>
/// <param name="Name">The name.</param>
/// <param name="Entity">What is enrolled.</param>
/// <param name="TriggerType">The trigger.</param>
/// <param name="SegmentId">The segment.</param>
/// <param name="ExitConditions">The exit conditions.</param>
/// <param name="IsActive">Whether the sequence enrols.</param>
/// <param name="Steps">The steps.</param>
public sealed record CrmAutomationSequenceDto(
    Guid Id,
    string Name,
    string Entity,
    string TriggerType,
    Guid? SegmentId,
    IReadOnlyList<string> ExitConditions,
    bool IsActive,
    IReadOnlyList<CrmAutomationStepDto> Steps)
{
    /// <summary>Builds the answer of a sequence.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <param name="steps">Its steps.</param>
    /// <returns>The answer.</returns>
    public static CrmAutomationSequenceDto From(CrmAutomationSequence sequence, IEnumerable<CrmAutomationStep> steps)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        return new CrmAutomationSequenceDto(
            sequence.Id,
            sequence.Name,
            sequence.Entity,
            sequence.TriggerType,
            sequence.SegmentId,
            CrmAutomationConditions.Split(sequence.ExitConditions),
            sequence.IsActive,
            [.. steps.OrderBy(s => s.Position).Select(CrmAutomationStepDto.From)]);
    }
}

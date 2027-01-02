// <copyright file="CrmAutomationStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>A step of a sequence.</summary>
/// <param name="Id">The id.</param>
/// <param name="Position">The order, from one.</param>
/// <param name="StepType">The kind.</param>
/// <param name="DelayDays">The days counted from the previous step.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The body.</param>
public sealed record CrmAutomationStepDto(Guid Id, int Position, string StepType, int DelayDays, string? Subject, string? Body)
{
    /// <summary>Builds the answer of a step.</summary>
    /// <param name="step">The step.</param>
    /// <returns>The answer.</returns>
    public static CrmAutomationStepDto From(CrmAutomationStep step)
    {
        ArgumentNullException.ThrowIfNull(step);
        return new CrmAutomationStepDto(step.Id, step.Position, step.StepType, step.DelayDays, step.Subject, step.Body);
    }
}

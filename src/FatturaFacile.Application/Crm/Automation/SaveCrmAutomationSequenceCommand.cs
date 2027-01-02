// <copyright file="SaveCrmAutomationSequenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Creates or changes a sequence; the steps sent replace the stored ones.</summary>
public sealed record SaveCrmAutomationSequenceCommand : ICommand<CrmAutomationSequenceDto>, ITransactionalRequest
{
    /// <summary>Gets the sequence, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets what is enrolled.</summary>
    public string? Entity { get; init; }

    /// <summary>Gets the trigger.</summary>
    public string? TriggerType { get; init; }

    /// <summary>Gets the segment.</summary>
    public Optional<Guid?> SegmentId { get; init; }

    /// <summary>Gets the exit conditions.</summary>
    public IReadOnlyList<string>? ExitConditions { get; init; }

    /// <summary>Gets whether the sequence enrols.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the ordered steps.</summary>
    public IReadOnlyList<CrmAutomationStepInput>? Steps { get; init; }
}

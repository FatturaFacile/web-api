// <copyright file="IWaveRuleBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// The fields shared by the create and the update of a wave rule.
/// </summary>
public interface IWaveRuleBody
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the lowest task priority the rule picks up (0 to 100).</summary>
    public Optional<int?> MinPriority { get; }

    /// <summary>Gets the due window of the tasks, in hours (0 to 720).</summary>
    public Optional<int?> DueWithinHours { get; }

    /// <summary>Gets the prefix of the task references the rule picks up.</summary>
    public Optional<string?> ReferencePrefix { get; }

    /// <summary>Gets the fewest tasks a wave needs (1 to 1000); 1 when not sent on creation.</summary>
    public Optional<int?> MinTasks { get; }

    /// <summary>Gets the most tasks a wave takes (1 to 1000); 50 when not sent on creation.</summary>
    public Optional<int?> MaxTasks { get; }

    /// <summary>Gets the priority of the rule (0 to 1000); 100 when not sent on creation.</summary>
    public Optional<int?> Priority { get; }

    /// <summary>Gets a value indicating whether the rule is used; true when not sent on creation.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}

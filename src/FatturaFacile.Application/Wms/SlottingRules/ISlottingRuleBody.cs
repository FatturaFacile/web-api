// <copyright file="ISlottingRuleBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// The fields shared by the create and the update of a slotting rule.
/// </summary>
public interface ISlottingRuleBody
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the ABC class the rule applies to ("A", "B" or "C").</summary>
    public Optional<string?> AbcClass { get; }

    /// <summary>Gets the lowest velocity the rule applies to.</summary>
    public Optional<decimal?> MinVelocity { get; }

    /// <summary>Gets the highest velocity the rule applies to.</summary>
    public Optional<decimal?> MaxVelocity { get; }

    /// <summary>Gets the bin type the rule sends items to.</summary>
    public Optional<string?> TargetBinType { get; }

    /// <summary>Gets the zone the rule sends items to.</summary>
    public Optional<Guid?> TargetZoneId { get; }

    /// <summary>Gets the priority of the rule (0 to 1000); 100 when not sent on creation.</summary>
    public Optional<int?> Priority { get; }

    /// <summary>Gets a value indicating whether the rule is used; true when not sent on creation.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}

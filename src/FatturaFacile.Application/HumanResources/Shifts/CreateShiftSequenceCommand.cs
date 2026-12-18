// <copyright file="CreateShiftSequenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Creates a rotation, a weekly pattern or a manual sequence of shift types; a null step is a free day.</summary>
public sealed record CreateShiftSequenceCommand : ICommand<ShiftSequenceDto>, ITransactionalRequest
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the pattern (see <see cref="Domain.HumanResources.ShiftSequencePatterns"/>).</summary>
    public Optional<string?> Pattern { get; init; }

    /// <summary>Gets the shift types of the steps; null is a free day.</summary>
    public Optional<IReadOnlyList<Guid?>?> Steps { get; init; }

    /// <summary>Gets a value indicating whether public holidays stay free.</summary>
    public Optional<bool?> SkipHolidays { get; init; }

    /// <summary>Gets a value indicating whether the sequence is generated.</summary>
    public Optional<bool?> IsActive { get; init; }
}

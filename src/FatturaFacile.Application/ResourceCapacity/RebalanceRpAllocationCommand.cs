// <copyright file="RebalanceRpAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Moves, hands over, splits or resizes an allocation to relieve an overloaded week; a rebalance is never refused for overload.</summary>
public sealed record RebalanceRpAllocationCommand : ICommand<RpAllocationOutcomeDto>, ITransactionalRequest
{
    /// <summary>Gets the allocation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the strategy: shift, reassign, split or resize.</summary>
    public Optional<string?> Strategy { get; init; }

    /// <summary>Gets the employee that takes the allocation, required to reassign.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the new first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the new last day.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the day the second part of a split starts on, required to split.</summary>
    public Optional<DateOnly?> SplitDate { get; init; }

    /// <summary>Gets the days to move the allocation (or the second part of a split) by.</summary>
    public Optional<int?> ShiftDays { get; init; }

    /// <summary>Gets the new hours per day.</summary>
    public Optional<decimal?> AllocatedHoursPerDay { get; init; }
}

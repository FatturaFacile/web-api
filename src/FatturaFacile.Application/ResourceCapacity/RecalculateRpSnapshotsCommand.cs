// <copyright file="RecalculateRpSnapshotsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Recomputes the weekly capacity snapshots of a window (one employee, or everyone), up to one year.</summary>
public sealed record RecalculateRpSnapshotsCommand : ICommand<RpRecalculationDto>, ITransactionalRequest
{
    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>Gets the last day, up to one year after the first.</summary>
    public Optional<DateOnly?> To { get; init; }

    /// <summary>Gets the employee, every employee when absent.</summary>
    public Optional<Guid?> EmployeeId { get; init; }
}

// <copyright file="SetWorkCenterCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Replaces the weekly calendar of a work center.</summary>
public sealed record SetWorkCenterCalendarCommand : ICommand<WorkCenterDto>, ITransactionalRequest
{
    /// <summary>Gets the work center.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the weekdays; those left out have no capacity.</summary>
    public Optional<IReadOnlyList<CalendarDayInput>?> Days { get; init; }
}

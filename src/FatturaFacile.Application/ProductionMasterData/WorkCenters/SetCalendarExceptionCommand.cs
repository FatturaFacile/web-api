// <copyright file="SetCalendarExceptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Sets the gross hours of one day, replacing an earlier exception of that day.</summary>
public sealed record SetCalendarExceptionCommand : ICommand<CapacityDayDto>, ITransactionalRequest
{
    /// <summary>Gets the work center.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> CalendarDate { get; init; }

    /// <summary>Gets the gross hours.</summary>
    public Optional<decimal?> AvailableHours { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}

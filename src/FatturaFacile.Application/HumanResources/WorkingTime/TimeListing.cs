// <copyright file="TimeListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>The grid columns of the working time lists.</summary>
public static class TimeListing
{
    /// <summary>Gets the clock event columns.</summary>
    public static GridColumnMap<ClockEvent> Events { get; } = new GridColumnMap<ClockEvent>()
        .Add("id", x => x.Id)
        .Add("occurred_at", x => x.OccurredAt)
        .Add("event_type", x => x.EventType)
        .Add("source", x => x.Source)
        .Add("work_location", x => x.WorkLocation)
        .Add("created_at", x => x.CreatedAt);
}

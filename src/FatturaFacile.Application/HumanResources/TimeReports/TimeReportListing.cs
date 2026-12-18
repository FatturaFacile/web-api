// <copyright file="TimeReportListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The grid columns of the working time reports.</summary>
public static class TimeReportListing
{
    /// <summary>Gets the columns of the history.</summary>
    public static GridColumnMap<TimeAuditRecord> Audit { get; } = new GridColumnMap<TimeAuditRecord>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.UserId)
        .Add("entity_type", x => x.EntityType)
        .Add("action", x => x.Action)
        .Add("actor_id", x => x.ActorId)
        .Add("occurred_at", x => x.OccurredAt);

    /// <summary>Gets the columns of the meal bookings.</summary>
    public static GridColumnMap<MealBooking> Meals { get; } = new GridColumnMap<MealBooking>()
        .Add("id", x => x.Id)
        .Add("meal_date", x => x.MealDate)
        .Add("meal_type", x => x.MealType)
        .Add("source", x => x.Source)
        .Add("occurred_at", x => x.OccurredAt);
}

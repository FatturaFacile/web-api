// <copyright file="ComplaintListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>The grid columns of complaints.</summary>
public static class ComplaintListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityComplaint> Columns { get; } = new GridColumnMap<QualityComplaint>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("customer_name", x => x.CustomerName)
        .Add("severity", x => x.Severity)
        .Add("status", x => x.Status)
        .Add("channel", x => x.Channel)
        .Add("received_at", x => x.ReceivedAt)
        .Add("owner_id", x => x.OwnerId);
}

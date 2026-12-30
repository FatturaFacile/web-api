// <copyright file="StatusDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>The availability of a component on one day, for the uptime bars of the status page (table "observability_status_daily").</summary>
public sealed class StatusDay : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the component, one of <see cref="StatusComponents"/>.</summary>
    public string Component { get; set; } = string.Empty;

    /// <summary>Gets or sets the day (UTC).</summary>
    public DateOnly Day { get; set; }

    /// <summary>Gets or sets the availability in percent.</summary>
    public double Availability { get; set; }

    /// <summary>Gets or sets the last change (UTC).</summary>
    public DateTime UpdatedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}

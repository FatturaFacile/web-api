// <copyright file="SaveMpsHorizonCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MasterSchedule.Horizons;

/// <summary>Creates a horizon, or changes it when <see cref="Id"/> is set.</summary>
public sealed record SaveMpsHorizonCommand : ICommand<MpsHorizonDto>, ITransactionalRequest
{
    /// <summary>Gets the horizon to change.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets a value indicating whether it is active.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? HorizonStart { get; init; }

    /// <summary>Gets the last day; the end of the fences when null.</summary>
    public DateOnly? HorizonEnd { get; init; }

    /// <summary>Gets the anchor date.</summary>
    public DateOnly? AnchorDate { get; init; }

    /// <summary>Gets the granularity.</summary>
    public string? BucketGranularity { get; init; }

    /// <summary>Gets the frozen days.</summary>
    public int? FrozenTimeFenceDays { get; init; }

    /// <summary>Gets the slushy days.</summary>
    public int? SlushyTimeFenceDays { get; init; }

    /// <summary>Gets the liquid days.</summary>
    public int? LiquidTimeFenceDays { get; init; }

    /// <summary>Gets the consumption rule.</summary>
    public string? NetDemandConsumptionRule { get; init; }

    /// <summary>Gets the backward window.</summary>
    public int? ConsumptionBackwardBuckets { get; init; }

    /// <summary>Gets the forward window.</summary>
    public int? ConsumptionForwardBuckets { get; init; }

    /// <summary>Gets the factory calendar.</summary>
    public Guid? WorkingCalendarId { get; init; }
}

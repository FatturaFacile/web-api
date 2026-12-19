// <copyright file="CreateTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Requests a business trip; it starts as a draft with the next progressive number.</summary>
public sealed record CreateTripCommand : ICommand<TravelTripDto>, ITransactionalRequest
{
    /// <summary>Gets the travelling employee; the current user when not sent (another employee needs a manager).</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the purpose.</summary>
    public string? Purpose { get; init; }

    /// <summary>Gets the destination city.</summary>
    public string? DestinationCity { get; init; }

    /// <summary>Gets the destination country (two letters).</summary>
    public string? DestinationCountry { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the departure time (HH:mm).</summary>
    public string? DepartureTime { get; init; }

    /// <summary>Gets the return time (HH:mm).</summary>
    public string? ReturnTime { get; init; }

    /// <summary>Gets the currency (EUR or CHF); the one of the jurisdiction when not sent.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the jurisdiction of the rates (IT or CH); the country of the company when not sent.</summary>
    public string? RateJurisdiction { get; init; }

    /// <summary>Gets the estimated budget.</summary>
    public decimal? EstimatedBudget { get; init; }

    /// <summary>Gets the advance asked for.</summary>
    public decimal? AdvanceAmount { get; init; }
}

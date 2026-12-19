// <copyright file="SaveMileageRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Creates a row of the mileage rate table, or replaces the one with the given identifier.</summary>
public sealed record SaveMileageRateCommand : ICommand<TravelMileageRateDto>, ITransactionalRequest
{
    /// <summary>Gets the rate to replace, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the jurisdiction (IT or CH).</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the vehicle type (car, motorcycle or bicycle).</summary>
    public string? VehicleType { get; init; }

    /// <summary>Gets the currency (EUR or CHF).</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the reimbursement per kilometre.</summary>
    public decimal? RatePerKm { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}

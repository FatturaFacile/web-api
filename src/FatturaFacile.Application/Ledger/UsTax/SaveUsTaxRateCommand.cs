// <copyright file="SaveUsTaxRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Adds a rate to a jurisdiction (Laravel "UsTaxController@storeRate") or updates the supplied fields of a rate ("updateRate").
/// </summary>
/// <param name="JurisdictionId">The jurisdiction of the new rate; <see langword="null"/> when a rate is updated.</param>
/// <param name="RateId">The rate to update, or <see langword="null"/> to add one.</param>
public sealed record SaveUsTaxRateCommand(Guid? JurisdictionId = null, Guid? RateId = null) : ICommand<UsTaxRateDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the rate in percent (required on creation, between 0 and 25).
    /// </summary>
    public Optional<decimal?> RatePercent { get; init; }

    /// <summary>
    /// Gets the first day the rate is in force (required on creation).
    /// </summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>
    /// Gets the last day the rate is in force; <see langword="null"/> leaves the period open.
    /// </summary>
    public Optional<DateOnly?> EffectiveTo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the rate applies to the shipping charge.
    /// </summary>
    public Optional<bool?> AppliesToShipping { get; init; }
}

// <copyright file="CreateCustomsConsolidationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Creates a consolidation.</summary>
public sealed record CreateCustomsConsolidationCommand : ICommand<CustomsConsolidationDto>, ITransactionalRequest
{
    /// <summary>Gets the reference.</summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>Gets the carrier.</summary>
    public Optional<string?> CarrierName { get; init; }

    /// <summary>Gets the day of departure.</summary>
    public Optional<DateOnly?> DepartureOn { get; init; }

    /// <summary>Gets the freight.</summary>
    public Optional<decimal?> FreightCost { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }
}

// <copyright file="ConfigureTechnicalCpqBomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;

/// <summary>
/// Configures a technical product and explodes its super bill of materials ("POST /api/v1/sales-bounded-context/cpq-configurations").
/// </summary>
public sealed record ConfigureTechnicalCpqBomCommand : ICommand<SbcCpqConfigurationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the quote identifier.
    /// </summary>
    public Optional<Guid?> QuoteId { get; init; }

    /// <summary>
    /// Gets the configuration code.
    /// </summary>
    public Optional<string?> ConfigurationCode { get; init; }

    /// <summary>
    /// Gets the product family (required).
    /// </summary>
    public Optional<string?> ProductFamily { get; init; }

    /// <summary>
    /// Gets the selected options.
    /// </summary>
    public Optional<JsonElement?> SelectedOptions { get; init; }

    /// <summary>
    /// Gets the super BOM items.
    /// </summary>
    public Optional<JsonElement?> SuperBomItems { get; init; }

    /// <summary>
    /// Gets the routing operations.
    /// </summary>
    public Optional<JsonElement?> RoutingOperations { get; init; }

    /// <summary>
    /// Gets the discount percentage.
    /// </summary>
    public Optional<decimal?> DiscountPct { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }
}

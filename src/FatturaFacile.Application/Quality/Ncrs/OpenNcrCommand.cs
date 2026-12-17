// <copyright file="OpenNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Opens an NCR; the affected lot goes into quarantine.</summary>
public sealed record OpenNcrCommand : ICommand<NcrDto>, ITransactionalRequest
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the source type.</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the severity.</summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>Gets the inspection.</summary>
    public Optional<Guid?> InspectionId { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>Gets the lot code.</summary>
    public Optional<string?> LotCode { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit.</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets the bin the goods are in.</summary>
    public Optional<Guid?> OriginLocationId { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }
}

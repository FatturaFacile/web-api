// <copyright file="ComplaintFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>The fields of a complaint that can be written.</summary>
public abstract record ComplaintFields
{
    /// <summary>Gets the customer name.</summary>
    public Optional<string?> CustomerName { get; init; }

    /// <summary>Gets the contact.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the day of reception.</summary>
    public Optional<DateOnly?> ReceivedAt { get; init; }

    /// <summary>Gets the channel.</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets the customer reference.</summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>Gets the product concerned.</summary>
    public Optional<string?> ProductDescription { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the severity.</summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerId { get; init; }
}

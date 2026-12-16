// <copyright file="OfficeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>The fields shared by the creation and the change of an enforcement office.</summary>
public abstract record OfficeFields : IOfficeBody
{
    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PostalCodeFrom { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PostalCodeTo { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Address { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PostalCode { get; init; }

    /// <inheritdoc/>
    public Optional<string?> City { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Canton { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Email { get; init; }
}

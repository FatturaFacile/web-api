// <copyright file="SaveUsTaxJurisdictionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Creates a sales tax jurisdiction (Laravel "UsTaxController@storeJurisdiction") or updates the supplied fields of one
/// ("updateJurisdiction"); the state and the level of a jurisdiction never change.
/// </summary>
/// <param name="Id">The jurisdiction to update, or <see langword="null"/> to create one.</param>
public sealed record SaveUsTaxJurisdictionCommand(Guid? Id = null) : ICommand<UsTaxJurisdictionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code (required on creation, at most 40 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the name (required on creation, at most 160 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the two letter state code (creation only).
    /// </summary>
    public Optional<string?> State { get; init; }

    /// <summary>
    /// Gets the level (creation only).
    /// </summary>
    public Optional<string?> Level { get; init; }

    /// <summary>
    /// Gets the county (required for a county, at most 80 characters).
    /// </summary>
    public Optional<string?> County { get; init; }

    /// <summary>
    /// Gets the city (required for a city, at most 80 characters).
    /// </summary>
    public Optional<string?> City { get; init; }

    /// <summary>
    /// Gets the ZIP prefix (required for a special district, at most 10 characters).
    /// </summary>
    public Optional<string?> ZipPrefix { get; init; }

    /// <summary>
    /// Gets a value indicating whether the jurisdiction is used by the calculation (update only).
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}

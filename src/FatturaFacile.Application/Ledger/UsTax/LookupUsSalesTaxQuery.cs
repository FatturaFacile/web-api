// <copyright file="LookupUsSalesTaxQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Looks up the sales tax rates that apply to a place (Laravel "UsTaxController@lookup"); the state is derived from the ZIP code
/// when it is not sent.
/// </summary>
public sealed record LookupUsSalesTaxQuery : IQuery<UsTaxLookupDto>
{
    /// <summary>
    /// Gets the two letter state code; required when there is no ZIP code.
    /// </summary>
    public string? State { get; init; }

    /// <summary>
    /// Gets the ZIP code; required when there is no state.
    /// </summary>
    public string? Zip { get; init; }

    /// <summary>
    /// Gets the county of the place.
    /// </summary>
    public string? County { get; init; }

    /// <summary>
    /// Gets the city of the place.
    /// </summary>
    public string? City { get; init; }

    /// <summary>
    /// Gets the day of the lookup; today when it is not sent.
    /// </summary>
    public DateOnly? Date { get; init; }
}

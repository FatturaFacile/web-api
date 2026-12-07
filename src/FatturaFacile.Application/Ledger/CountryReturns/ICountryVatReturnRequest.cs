// <copyright file="ICountryVatReturnRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// The period and the credit of a national VAT return request.
/// </summary>
public interface ICountryVatReturnRequest
{
    /// <summary>
    /// Gets the first day of the return.
    /// </summary>
    public DateOnly? From { get; }

    /// <summary>
    /// Gets the last day of the return.
    /// </summary>
    public DateOnly? To { get; }

    /// <summary>
    /// Gets the credit that is set against the VAT due (zero when absent).
    /// </summary>
    public decimal? Credit { get; }
}

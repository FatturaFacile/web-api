// <copyright file="SchoolQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// The quote of a school trip.
/// </summary>
/// <param name="FreeTeachers">The teachers who travel free.</param>
/// <param name="ChargedTeachers">The teachers who pay.</param>
/// <param name="PicnicSeats">The seats of the picnic area.</param>
/// <param name="TotalAmount">The total, VAT excluded.</param>
public sealed record SchoolQuoteDto(int FreeTeachers, int ChargedTeachers, int PicnicSeats, decimal TotalAmount)
{
    /// <summary>Builds the quote.</summary>
    /// <param name="quote">The calculated quote.</param>
    /// <returns>The quote.</returns>
    public static SchoolQuoteDto From(SchoolQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return new SchoolQuoteDto(quote.FreeTeachers, quote.ChargedTeachers, quote.PicnicSeats, quote.TotalAmount);
    }
}

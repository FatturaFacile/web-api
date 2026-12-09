// <copyright file="SchoolQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// The price of a school trip.
/// </summary>
/// <param name="FreeTeachers">The teachers who travel free.</param>
/// <param name="ChargedTeachers">The teachers who pay like a student.</param>
/// <param name="PicnicSeats">The seats of the picnic area the group needs.</param>
/// <param name="TotalAmount">The total, VAT excluded.</param>
public sealed record SchoolQuote(int FreeTeachers, int ChargedTeachers, int PicnicSeats, decimal TotalAmount);

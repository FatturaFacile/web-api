// <copyright file="SchoolInvoiceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// A line of the invoice of a school trip.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price, VAT excluded.</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
public sealed record SchoolInvoiceLine(string Description, int Quantity, decimal UnitPrice, decimal TaxRate);

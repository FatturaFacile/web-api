// <copyright file="SchoolInvoiceReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// The invoice created for a school trip.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
public sealed record SchoolInvoiceReference(Guid InvoiceId, string InvoiceNumber);

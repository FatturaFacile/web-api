// <copyright file="ISchoolInvoiceIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// The port towards the invoicing engine: the park describes what to bill (lines, split payment, CIG and CUP, IPA office code) and
/// the adapter creates the invoice, so the electronic invoice itself is never built here.
/// </summary>
public interface ISchoolInvoiceIssuer
{
    /// <summary>Creates the invoice of a school trip; nothing is saved.</summary>
    /// <param name="booking">The booking; its customer contact is set when the institute had none.</param>
    /// <param name="lines">The lines of the invoice.</param>
    /// <param name="wording">The notes of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    public Task<SchoolInvoiceReference> IssueAsync(SchoolBooking booking, IReadOnlyList<SchoolInvoiceLine> lines, string wording, CancellationToken cancellationToken);
}

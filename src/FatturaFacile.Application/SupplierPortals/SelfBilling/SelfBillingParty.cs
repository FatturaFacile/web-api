// <copyright file="SelfBillingParty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Name, tax identifiers, seat and bank details of one party of a document.</summary>
/// <param name="Name">The name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="VatNumber">The vat number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="Uid">The uid.</param>
/// <param name="Street">The street.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Province">The province.</param>
/// <param name="Country">The country.</param>
/// <param name="Iban">The iban.</param>
/// <param name="QrIban">The qr iban.</param>
/// <param name="Email">The email.</param>
/// <param name="Language">The language.</param>
/// <param name="SdiCode">The sdi code.</param>
/// <param name="Pec">The pec.</param>
public sealed record SelfBillingParty(string Name, string? FirstName, string? LastName, string? VatNumber, string? FiscalCode, string? Uid, string? Street, string? PostalCode, string? City, string? Province, string Country, string? Iban, string? QrIban, string? Email, string? Language, string? SdiCode, string? Pec);

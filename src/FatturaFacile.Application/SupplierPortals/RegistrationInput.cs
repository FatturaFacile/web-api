// <copyright file="RegistrationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The company data a supplier registers.</summary>
/// <param name="LegalName">The legal name.</param>
/// <param name="Country">IT or CH.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="TaxCode">The tax code.</param>
/// <param name="AddressLine">The address.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="ContactName">The contact person.</param>
/// <param name="ContactEmail">The address of the contact person.</param>
/// <param name="ContactPhone">The phone of the contact person.</param>
public sealed record RegistrationInput(
    string? LegalName = null,
    string? Country = null,
    string? VatNumber = null,
    string? TaxCode = null,
    string? AddressLine = null,
    string? PostalCode = null,
    string? City = null,
    string? ContactName = null,
    string? ContactEmail = null,
    string? ContactPhone = null);

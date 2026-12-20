// <copyright file="ArubaAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The credentials of a company at Aruba, in clear text and only for the time of a call.</summary>
/// <param name="Environment">The environment, see <see cref="Domain.ArubaEInvoicing.ArubaEnvironments"/>.</param>
/// <param name="Username">The user name.</param>
/// <param name="Password">The password.</param>
/// <param name="CountryCode">The country of the company.</param>
/// <param name="VatCode">The VAT number of the company.</param>
public sealed record ArubaAccount(string Environment, string? Username, string? Password, string? CountryCode, string? VatCode);

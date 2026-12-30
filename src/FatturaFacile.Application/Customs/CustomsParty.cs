// <copyright file="CustomsParty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>A party of a declaration as customs names it.</summary>
/// <param name="Name">The name.</param>
/// <param name="Street">The street with the house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Country">The country.</param>
/// <param name="VatNumber">The VAT number.</param>
public sealed record CustomsParty(string? Name, string? Street, string? PostalCode, string? City, string? Country, string? VatNumber = null);

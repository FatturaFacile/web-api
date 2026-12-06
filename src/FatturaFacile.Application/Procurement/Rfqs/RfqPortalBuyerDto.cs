// <copyright file="RfqPortalBuyerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The buying company shown in the bidding portal.
/// </summary>
/// <param name="Name">The legal name (the tenant name when there is none).</param>
/// <param name="Country">The country code.</param>
/// <param name="VatNumber">The VAT number.</param>
public sealed record RfqPortalBuyerDto(string Name, string Country, string? VatNumber);

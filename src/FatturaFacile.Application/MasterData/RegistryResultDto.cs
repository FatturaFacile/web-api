// <copyright file="RegistryResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>One company as certified by an official registry.</summary>
/// <param name="RegistrySource">The registry.</param>
/// <param name="LegalName">The legal name.</param>
/// <param name="UidCheNumber">The Swiss UID.</param>
/// <param name="ItalianVatNumber">The Italian VAT number.</param>
/// <param name="EuVatNumber">The EU VAT number.</param>
/// <param name="TaxCodeCodiceFiscale">The tax code.</param>
/// <param name="ReaNumberAndProvince">The REA number.</param>
/// <param name="ShareCapital">The share capital.</param>
/// <param name="LegalForm">The legal form.</param>
/// <param name="VatActiveStatus">The status.</param>
/// <param name="SdiRecipientCode">The SDI code.</param>
/// <param name="PecAddress">The certified mail.</param>
/// <param name="RegisteredAddress">The office.</param>
/// <param name="Relevance">The relevance.</param>
public sealed record RegistryResultDto(
    string RegistrySource,
    string LegalName,
    string? UidCheNumber,
    string? ItalianVatNumber,
    string? EuVatNumber,
    string? TaxCodeCodiceFiscale,
    string? ReaNumberAndProvince,
    decimal? ShareCapital,
    string LegalForm,
    string VatActiveStatus,
    string? SdiRecipientCode,
    string? PecAddress,
    RegisteredAddressDto RegisteredAddress,
    int Relevance);

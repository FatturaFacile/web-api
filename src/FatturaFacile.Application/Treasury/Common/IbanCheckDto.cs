// <copyright file="IbanCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The verdict on an IBAN (Laravel "IbanValidator::check").
/// </summary>
/// <param name="Iban">The IBAN without spaces, in capitals.</param>
/// <param name="IsValid">Whether the IBAN is formally valid.</param>
/// <param name="Country">The country code, or <see langword="null"/> when the country is unknown.</param>
/// <param name="Reason">Why the IBAN is not valid: invalid_format, unknown_country, invalid_length or invalid_checksum.</param>
public sealed record IbanCheckDto(string Iban, bool IsValid, string? Country, string? Reason);

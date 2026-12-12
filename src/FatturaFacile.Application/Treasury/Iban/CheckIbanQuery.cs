// <copyright file="CheckIbanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Iban;

/// <summary>
/// Checks the format, the country, the length and the checksum of an IBAN ("POST /api/v1/treasury/iban/check").
/// </summary>
public sealed record CheckIbanQuery : IQuery<IbanCheckDto>
{
    /// <summary>Gets the IBAN, at most 64 characters.</summary>
    public Optional<string?> Iban { get; init; }
}

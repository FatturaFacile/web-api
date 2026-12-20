// <copyright file="PagoPaSplitInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>A split rule as the request sent it; every field may be absent.</summary>
/// <param name="Iban">The IBAN of the beneficiary.</param>
/// <param name="Label">The description of the transfer.</param>
/// <param name="Kind">The kind of beneficiary.</param>
/// <param name="Percentage">The share, in percent.</param>
/// <param name="AmountCents">The fixed amount, in cents.</param>
public sealed record PagoPaSplitInput(
    Optional<string?> Iban,
    Optional<string?> Label,
    Optional<string?> Kind,
    Optional<decimal?> Percentage,
    Optional<decimal?> AmountCents);

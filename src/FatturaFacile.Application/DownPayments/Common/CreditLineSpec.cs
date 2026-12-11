// <copyright file="CreditLineSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The net a credit note takes back at one VAT rate, as the client sent it.
/// </summary>
/// <param name="VatRate">The VAT rate in percent (required, 0 to 100).</param>
/// <param name="Net">The net (required, greater than zero, two decimals).</param>
public sealed record CreditLineSpec(Optional<decimal?> VatRate, Optional<decimal?> Net);

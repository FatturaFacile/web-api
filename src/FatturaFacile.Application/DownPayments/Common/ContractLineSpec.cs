// <copyright file="ContractLineSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A line of the supply of a contract source, as the client sent it.
/// </summary>
/// <param name="Description">The description (at most 500 characters).</param>
/// <param name="VatRate">The VAT rate in percent (required, 0 to 100).</param>
/// <param name="Net">The net (required, greater than zero, two decimals).</param>
public sealed record ContractLineSpec(Optional<string?> Description, Optional<decimal?> VatRate, Optional<decimal?> Net);

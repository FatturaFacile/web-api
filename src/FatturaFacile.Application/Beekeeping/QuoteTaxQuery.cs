// <copyright file="QuoteTaxQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The VAT of a sale of apiculture products; nothing is saved.
/// </summary>
/// <param name="Country">The country.</param>
/// <param name="ProductKind">The product kind.</param>
/// <param name="SaleChannel">The sale channel.</param>
/// <param name="NetAmount">The net amount.</param>
public sealed record QuoteTaxQuery(string? Country, string? ProductKind, string? SaleChannel, decimal? NetAmount) : IQuery<TaxQuoteDto>;

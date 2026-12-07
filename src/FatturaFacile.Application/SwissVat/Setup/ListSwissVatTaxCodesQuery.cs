// <copyright file="ListSwissVatTaxCodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Lists the Swiss VAT tax codes of the tenant together with the shared ones ("GET /api/v1/swiss-vat/tax-codes").
/// </summary>
public sealed record ListSwissVatTaxCodesQuery : IQuery<IReadOnlyList<SwissVatTaxCodeDto>>;

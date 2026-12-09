// <copyright file="CustomsOriginInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// What the preferential origin of an invoice is decided from.
/// </summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Items">Its lines.</param>
/// <param name="Tenant">The company.</param>
/// <param name="ImporterCountry">The country of the customer.</param>
/// <param name="Agreements">The active agreements.</param>
/// <param name="AuthorizationOverride">The authorization number given by the caller.</param>
public sealed record CustomsOriginInput(
    Invoice Invoice,
    IReadOnlyList<InvoiceItem> Items,
    Tenant Tenant,
    string? ImporterCountry,
    IReadOnlyList<FreeTradeAgreement> Agreements,
    string? AuthorizationOverride);

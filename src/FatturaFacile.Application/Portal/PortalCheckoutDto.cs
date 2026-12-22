// <copyright file="PortalCheckoutDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Hosted payment page details returned by POST /api/v1/portal/invoices/{id}/checkout.
/// </summary>
/// <param name="InvoiceId">The invoice identifier.</param>
/// <param name="Provider">The payment gateway provider.</param>
/// <param name="PaymentMethod">The selected payment method, if any.</param>
/// <param name="Amount">The amount to collect, serialized with two decimals.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="Url">The hosted payment page URL.</param>
public sealed record PortalCheckoutDto(
    Guid InvoiceId,
    string Provider,
    string? PaymentMethod,
    [property: FixedScaleDecimal(2)] decimal Amount,
    string Currency,
    string Url);

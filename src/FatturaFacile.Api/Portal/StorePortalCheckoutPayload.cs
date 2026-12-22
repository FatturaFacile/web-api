// <copyright file="StorePortalCheckoutPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Request body for POST /api/v1/portal/invoices/{id}/checkout.
/// </summary>
/// <param name="PaymentMethod">The optional selected payment method.</param>
public sealed record StorePortalCheckoutPayload(string? PaymentMethod);

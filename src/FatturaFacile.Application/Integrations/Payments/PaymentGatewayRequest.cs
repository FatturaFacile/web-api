// <copyright file="PaymentGatewayRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>What a provider needs to open a payment page.</summary>
/// <param name="Reference">Our own reference of the link.</param>
/// <param name="Amount">The amount, computed by this application.</param>
/// <param name="Currency">The ISO currency code.</param>
/// <param name="Description">The text shown to the payer.</param>
/// <param name="PaymentMethod">The method picked, if any.</param>
/// <param name="PublicBaseUrl">The public address of this application.</param>
public sealed record PaymentGatewayRequest(Guid Reference, decimal Amount, string Currency, string Description, string? PaymentMethod, string PublicBaseUrl);

// <copyright file="CreatePortalInvoiceCheckoutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Checkout;

/// <summary>
/// Opens a hosted payment page for the open balance of an invoice in the customer portal.
/// </summary>
/// <param name="BearerToken">The portal bearer session token.</param>
/// <param name="InvoiceId">The invoice identifier.</param>
/// <param name="PaymentMethod">The optional requested payment method.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record CreatePortalInvoiceCheckoutCommand(
    string? BearerToken,
    Guid InvoiceId,
    string? PaymentMethod,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalCheckoutDto>;

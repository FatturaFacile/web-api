// <copyright file="CreatePaymentLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Creates a hosted payment page for the open balance of an invoice. The amount is never taken from the client.</summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="PaymentMethod">The method, if the page is for one only.</param>
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Built by the host.")]
public sealed record CreatePaymentLinkCommand(Guid? InvoiceId, string? PaymentMethod) : ICommand<PaymentLinkDto>
{
    /// <summary>Gets the public address of this application; set by the host, never read from the body.</summary>
    [JsonIgnore]
    public string PublicBaseUrl { get; init; } = string.Empty;
}

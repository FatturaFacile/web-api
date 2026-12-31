// <copyright file="ProcessPaymentWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>A call of the payment provider of a tenant; the signature of the body is the credential.</summary>
/// <param name="TenantId">The tenant of the address.</param>
/// <param name="Body">The raw body.</param>
/// <param name="Signatures">The signature headers, by header name.</param>
public sealed record ProcessPaymentWebhookCommand(Guid TenantId, string Body, IReadOnlyDictionary<string, string> Signatures) : ICommand<bool>, ITransactionalRequest;

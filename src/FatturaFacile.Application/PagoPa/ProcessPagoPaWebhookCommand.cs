// <copyright file="ProcessPagoPaWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Takes in a telematic receipt (RT) PagoPA sends to the public webhook of a configuration; the signature of the call is the credential.</summary>
/// <param name="Slug">The secret part of the address of the webhook.</param>
/// <param name="Body">The raw body of the call.</param>
/// <param name="Signature">The signature the call carries.</param>
public sealed record ProcessPagoPaWebhookCommand(string Slug, string Body, string? Signature) : ICommand<PagoPaRtReceiptDto>;

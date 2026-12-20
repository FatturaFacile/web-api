// <copyright file="ProcessArubaWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Processes a call of Aruba to the public webhook; the secret of the call is the credential.</summary>
/// <param name="Endpoint">The endpoint in the address, see <see cref="Domain.ArubaEInvoicing.ArubaWebhookEndpoints"/>.</param>
/// <param name="Call">The call.</param>
public sealed record ProcessArubaWebhookCommand(string Endpoint, ArubaWebhookCall Call) : ICommand<ArubaWebhookResultDto>;

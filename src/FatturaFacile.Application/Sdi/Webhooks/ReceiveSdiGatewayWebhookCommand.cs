// <copyright file="ReceiveSdiGatewayWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Sdi.Webhooks;

/// <summary>
/// Wakes up the read of a channel when its API provider signals news.
/// </summary>
/// <param name="TenantId">The tenant named by the address of the webhook.</param>
/// <param name="Call">The credentials of the call.</param>
public sealed record ReceiveSdiGatewayWebhookCommand(Guid TenantId, SdiWebhookCall Call) : ICommand<Unit>, ITransactionalRequest;

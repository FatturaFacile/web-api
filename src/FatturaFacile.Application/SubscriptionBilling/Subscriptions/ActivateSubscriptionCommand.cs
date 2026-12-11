// <copyright file="ActivateSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Activates a subscription that waits for an approval (pending or draft): it starts in trial while its trial runs, active otherwise.
/// Any other status answers 422.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record ActivateSubscriptionCommand(Guid SubscriptionId) : ICommand<SubscriptionDto>, ITransactionalRequest;

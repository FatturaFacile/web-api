// <copyright file="ReactivateSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Resumes a paused or suspended subscription; the periods that ended during the pause are skipped, not billed.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record ReactivateSubscriptionCommand(Guid SubscriptionId) : ICommand<SubscriptionDto>, ITransactionalRequest;

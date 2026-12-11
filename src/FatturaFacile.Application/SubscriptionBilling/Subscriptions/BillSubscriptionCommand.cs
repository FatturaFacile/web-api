// <copyright file="BillSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Bills the periods of a subscription that are due today: one invoice per period; billing again creates nothing.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record BillSubscriptionCommand(Guid SubscriptionId) : ICommand<BillResultDto>, ITransactionalRequest;

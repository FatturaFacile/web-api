// <copyright file="GetPortalSubscriptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Portal;

/// <summary>
/// Gets the subscriptions of the customer of a portal link, with their issued invoices. The secret token of the link is the credential.
/// </summary>
/// <param name="Token">The token of the link.</param>
public sealed record GetPortalSubscriptionsQuery(string? Token) : IQuery<IReadOnlyList<PortalSubscriptionDto>>;

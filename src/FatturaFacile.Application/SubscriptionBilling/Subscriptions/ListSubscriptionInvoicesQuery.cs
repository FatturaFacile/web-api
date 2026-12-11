// <copyright file="ListSubscriptionInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Lists the billed periods of a subscription with their invoices, proration invoices, credit notes and failed attempts, oldest first.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record ListSubscriptionInvoicesQuery(Guid SubscriptionId) : IQuery<IReadOnlyList<InvoiceScheduleDto>>;

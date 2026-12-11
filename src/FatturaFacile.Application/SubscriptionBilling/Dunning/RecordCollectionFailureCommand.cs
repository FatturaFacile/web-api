// <copyright file="RecordCollectionFailureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Records a failed collection of an invoice of a subscription (a returned direct debit, a declined card): it opens or updates the
/// dunning case, schedules the next retry and marks the subscription past due.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record RecordCollectionFailureCommand(Guid SubscriptionId) : ICommand<DunningRecordDto>, ITransactionalRequest
{
    /// <summary>Gets the invoice whose collection failed (required: an issued, unpaid invoice of the subscription).</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets why the collection failed (at most 255 characters).</summary>
    public Optional<string?> Reason { get; init; }
}

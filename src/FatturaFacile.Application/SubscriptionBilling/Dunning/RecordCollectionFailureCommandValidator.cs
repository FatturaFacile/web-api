// <copyright file="RecordCollectionFailureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Validates <see cref="RecordCollectionFailureCommand"/>, worded like the Laravel "CollectionFailureRequest".
/// </summary>
public sealed class RecordCollectionFailureCommandValidator : AbstractValidator<RecordCollectionFailureCommand>
{
    private const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordCollectionFailureCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The invoices.</param>
    public RecordCollectionFailureCommandValidator(IRepository<Invoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "invoice_id", command.InvoiceId, Presence.Required);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonMaxLength);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.InvoiceId.Value is { } invoiceId && !await invoices.AnyAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "invoice_id", "The selected invoice id is invalid.");
            }
        });
    }
}

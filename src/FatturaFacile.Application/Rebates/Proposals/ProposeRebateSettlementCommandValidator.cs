// <copyright file="ProposeRebateSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Validates <see cref="ProposeRebateSettlementCommand"/>, worded like the Laravel "ProposalRequest": the execution mode is required, the
/// supplier invoice is required for a set-off and must exist in the company.
/// </summary>
public sealed class ProposeRebateSettlementCommandValidator : AbstractValidator<ProposeRebateSettlementCommand>
{
    private const decimal MaxTaxRate = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProposeRebateSettlementCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The supplier invoices.</param>
    public ProposeRebateSettlementCommandValidator(IRepository<PassiveInvoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "execution_mode", command.ExecutionMode, Presence.Required, RebateExecutionModes.All);
            ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Optional, 0m, MaxTaxRate);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, RebateSettlement.NotesMaxLength);
            var setOff = string.Equals(command.ExecutionMode.Value, RebateExecutionModes.ApSetOff, StringComparison.Ordinal);
            if (setOff && command.PassiveInvoiceId.Value is null)
            {
                ContractRules.Add(failures, "passive_invoice_id", "The passive invoice id field is required when execution mode is ap_set_off.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.PassiveInvoiceId.Value is { } invoiceId && !await invoices.AnyAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "passive_invoice_id", "The selected passive invoice id is invalid.");
            }
        });
    }
}

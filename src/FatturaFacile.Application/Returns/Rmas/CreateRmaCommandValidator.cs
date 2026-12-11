// <copyright file="CreateRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="CreateRmaCommand"/> (Laravel "RmaRequest" on POST).
/// </summary>
public sealed class CreateRmaCommandValidator : AbstractValidator<CreateRmaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRmaCommandValidator"/> class.
    /// </summary>
    public CreateRmaCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, CreateRmaCommand command)
    {
        _ = ContractRules.Filled(failures, "contact_id", command.ContactId, Presence.Required);
        var invoice = ContractRules.Filled(failures, "invoice_id", command.InvoiceId, Presence.Optional);
        var order = ContractRules.Filled(failures, "sales_order_id", command.SalesOrderId, Presence.Optional);
        if (!invoice && !order)
        {
            ContractRules.Add(failures, "invoice_id", "The invoice id field is required when sales order id is not present.");
            ContractRules.Add(failures, "sales_order_id", "The sales order id field is required when invoice id is not present.");
        }

        ContractRules.Text(failures, "reason_code", command.ReasonCode, Presence.Required, ReturnReasonCode.CodeMaxLength);
        _ = ContractRules.Filled(failures, "requested_on", command.RequestedOn, Presence.Optional);
        _ = ContractRules.Filled(failures, "override_window", command.OverrideWindow, Presence.Optional);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, Rma.NotesMaxLength);
        RmaLineRules.Lines(failures, command.Lines, Presence.Required);
    }
}

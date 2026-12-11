// <copyright file="CreateCustomerReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Validates <see cref="CreateCustomerReturnCommand"/> (Laravel "CustomerReturnStoreRequest").
/// </summary>
public sealed class CreateCustomerReturnCommandValidator : AbstractValidator<CreateCustomerReturnCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCustomerReturnCommandValidator"/> class.
    /// </summary>
    public CreateCustomerReturnCommandValidator()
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

    private static void Check(List<ValidationFailure> failures, CreateCustomerReturnCommand command)
    {
        _ = ContractRules.Filled(failures, "contact_id", command.ContactId, Presence.Required);
        _ = ContractRules.Filled(failures, "invoice_id", command.InvoiceId, Presence.Optional);
        _ = ContractRules.Filled(failures, "delivery_note_id", command.DeliveryNoteId, Presence.Optional);
        _ = ContractRules.Filled(failures, "sales_order_id", command.SalesOrderId, Presence.Optional);
        _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
        ContractRules.Text(failures, "reason_code", command.ReasonCode, Presence.Required, ReturnReasonCode.CodeMaxLength);
        ContractRules.OneOf(failures, "channel", command.Channel, Presence.Optional, CustomerReturnChannels.All);
        _ = ContractRules.Filled(failures, "requested_on", command.RequestedOn, Presence.Optional);
        _ = ContractRules.Filled(failures, "override_window", command.OverrideWindow, Presence.Optional);
        ContractRules.Amount(failures, "restocking_fee_percent", command.RestockingFeePercent, Presence.Optional, 0m, 100m);
        ContractRules.Text(failures, "carrier", command.Carrier, Presence.Optional, CustomerReturn.CarrierMaxLength);
        ContractRules.Text(failures, "return_tracking_number", command.ReturnTrackingNumber, Presence.Optional, CustomerReturn.TrackingMaxLength);
        ReturnLineRules.PhotoUrls(failures, "photo_urls", command.PhotoUrls);
        ContractRules.Text(failures, "customer_notes", command.CustomerNotes, Presence.Optional, CustomerReturn.NotesMaxLength);
        ContractRules.Text(failures, "internal_notes", command.InternalNotes, Presence.Optional, CustomerReturn.NotesMaxLength);
        ReturnLineRules.Lines(failures, command.Lines, detailed: true);
    }
}

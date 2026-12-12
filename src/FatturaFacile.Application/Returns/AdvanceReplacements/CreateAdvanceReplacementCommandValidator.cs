// <copyright file="CreateAdvanceReplacementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Validates <see cref="CreateAdvanceReplacementCommand"/> (Laravel "AdvanceReplacementStoreRequest").
/// </summary>
public sealed class CreateAdvanceReplacementCommandValidator : AbstractValidator<CreateAdvanceReplacementCommand>
{
    /// <summary>The largest quantity.</summary>
    public const decimal MaxQuantity = 1_000_000_000m;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateAdvanceReplacementCommandValidator"/> class.
    /// </summary>
    public CreateAdvanceReplacementCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "customer_return_id", command.CustomerReturnId, Presence.Optional);
            _ = ContractRules.Filled(failures, "rma_id", command.RmaId, Presence.Optional);
            _ = ContractRules.Filled(failures, "contact_id", command.ContactId, Presence.Required);
            _ = ContractRules.Filled(failures, "original_invoice_id", command.OriginalInvoiceId, Presence.Optional);
            _ = ContractRules.Filled(failures, "faulty_product_id", command.FaultyProductId, Presence.Required);
            ContractRules.Text(failures, "faulty_serial_number", command.FaultySerialNumber, Presence.Optional, AdvanceReplacement.SerialMaxLength);
            _ = ContractRules.Filled(failures, "replacement_product_id", command.ReplacementProductId, Presence.Optional);
            ContractRules.Text(failures, "replacement_serial_number", command.ReplacementSerialNumber, Presence.Optional, AdvanceReplacement.SerialMaxLength);
            ContractRules.OneOf(failures, "replacement_unit_type", command.ReplacementUnitType, Presence.Optional, ReplacementUnitTypes.All);
            _ = ContractRules.Filled(failures, "refurbished_item_id", command.RefurbishedItemId, Presence.Optional);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, 0m, MaxQuantity, minExclusive: true);
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
            _ = ContractRules.Filled(failures, "shipped_on", command.ShippedOn, Presence.Optional);
            SlaDays(failures, command);
            ContractRules.Amount(failures, "penalty_amount", command.PenaltyAmount, Presence.Optional, 0m, AdvanceReplacement.MaxPenalty);
            Currency(failures, command);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, AdvanceReplacement.NotesMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void SlaDays(List<ValidationFailure> failures, CreateAdvanceReplacementCommand command)
    {
        if (!ContractRules.Filled(failures, "sla_days", command.SlaDays, Presence.Optional))
        {
            return;
        }

        var days = command.SlaDays.Value!.Value;
        if (days < 1)
        {
            ContractRules.Add(failures, "sla_days", "The sla days field must be at least 1.");
        }
        else if (days > AdvanceReplacement.MaxSlaDays)
        {
            ContractRules.Add(failures, "sla_days", "The sla days field must not be greater than 365.");
        }
    }

    private static void Currency(List<ValidationFailure> failures, CreateAdvanceReplacementCommand command)
    {
        if (command.Currency.Value is { } code && code.Length != AdvanceReplacement.CurrencyLength)
        {
            ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
        }
    }
}

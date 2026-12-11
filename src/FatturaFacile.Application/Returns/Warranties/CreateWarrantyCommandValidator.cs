// <copyright file="CreateWarrantyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Validates <see cref="CreateWarrantyCommand"/> (Laravel "WarrantyRequest" on POST).
/// </summary>
public sealed class CreateWarrantyCommandValidator : AbstractValidator<CreateWarrantyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateWarrantyCommandValidator"/> class.
    /// </summary>
    public CreateWarrantyCommandValidator()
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

    private static void Check(List<ValidationFailure> failures, CreateWarrantyCommand command)
    {
        _ = ContractRules.Filled(failures, "product_id", command.ProductId, Presence.Required);
        _ = ContractRules.Filled(failures, "contact_id", command.ContactId, Presence.Required);
        _ = ContractRules.Filled(failures, "invoice_id", command.InvoiceId, Presence.Optional);

        var hasSerial = command.SerialNumber.Value is not null;
        var hasLot = command.LotNumber.Value is not null;
        ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, Warranty.IdentifierMaxLength);
        ContractRules.Text(failures, "lot_number", command.LotNumber, Presence.Optional, Warranty.IdentifierMaxLength);
        if (!hasSerial && !hasLot)
        {
            ContractRules.Add(failures, "serial_number", "The serial number field is required when lot number is not present.");
            ContractRules.Add(failures, "lot_number", "The lot number field is required when serial number is not present.");
        }

        var starts = ContractRules.Filled(failures, "starts_on", command.StartsOn, Presence.Required);
        var ends = ContractRules.Filled(failures, "ends_on", command.EndsOn, Presence.Required);
        if (starts && ends && command.EndsOn.Value < command.StartsOn.Value)
        {
            ContractRules.Add(failures, "ends_on", "The ends on field must be a date after or equal to starts on.");
        }

        ContractRules.OneOf(failures, "coverage_type", command.CoverageType, Presence.Optional, WarrantyCoverageTypes.All);
        ContractRules.Text(failures, "coverage_terms", command.CoverageTerms, Presence.Optional, Warranty.TextMaxLength);
    }
}

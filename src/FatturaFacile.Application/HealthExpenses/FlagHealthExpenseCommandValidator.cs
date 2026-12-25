// <copyright file="FlagHealthExpenseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FluentValidation;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Validates <see cref="FlagHealthExpenseCommand"/>.</summary>
public sealed class FlagHealthExpenseCommandValidator : AbstractValidator<FlagHealthExpenseCommand>
{
    private static readonly string[] ExpenseFlags = ["1", "2"];

    /// <summary>Initializes a new instance of the <see cref="FlagHealthExpenseCommandValidator"/> class.</summary>
    public FlagHealthExpenseCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(FlagHealthExpenseCommand command, ValidationContext<FlagHealthExpenseCommand> context)
    {
        HealthExpenseChecks.Required(context, "document_type", command.DocumentType is null);
        HealthExpenseChecks.OneOf(context, "document_type", command.DocumentType, HealthExpenseDocumentTypes.All);
        HealthExpenseChecks.Required(context, "document_id", command.DocumentId is null);
        HealthExpenseChecks.Required(context, "expense_type", command.ExpenseType is null);
        HealthExpenseChecks.OneOf(context, "expense_type", command.ExpenseType, HealthExpenseTypes.All);
        HealthExpenseChecks.OneOf(context, "expense_flag", command.ExpenseFlag, ExpenseFlags);
        HealthExpenseChecks.Required(context, "payment_date", command.PaymentDate is null);
        if (command.Amount is { } amount && (Math.Round(amount, 2, MidpointRounding.AwayFromZero) <= 0m || amount > 99999.99m))
        {
            context.AddFailure("amount", "The amount field must be greater than 0 and not greater than 99999.99.");
        }

        if (command.TaxRate is < 0m or > 99.99m)
        {
            context.AddFailure("tax_rate", "The tax rate field must be between 0 and 99.99.");
        }
        else if (command.TaxRate is not null && command.VatNature is not null)
        {
            context.AddFailure("tax_rate", "The tax rate field prohibits vat nature from being present.");
        }

        HealthExpenseChecks.MaxLength(context, "vat_nature", command.VatNature, 4);
        HealthExpenseChecks.Matches(context, "device_number", command.DeviceNumber, "^[0-9]{1,3}$");
        HealthExpenseChecks.Required(context, "patient_fiscal_code", command.PatientFiscalCode is null && command.PatientOpposition != true);
        HealthExpenseChecks.Matches(context, "patient_fiscal_code", command.PatientFiscalCode, "^[A-Za-z0-9]{16}$");
        HealthExpenseChecks.Required(context, "payment_traceable", command.PaymentTraceable is null);
    }
}

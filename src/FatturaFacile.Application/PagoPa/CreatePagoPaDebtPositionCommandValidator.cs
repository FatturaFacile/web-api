// <copyright file="CreatePagoPaDebtPositionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Validates <see cref="CreatePagoPaDebtPositionCommand"/>.</summary>
public sealed class CreatePagoPaDebtPositionCommandValidator : AbstractValidator<CreatePagoPaDebtPositionCommand>
{
    private const int FiscalCodeMax = 16;
    private const int NameMax = 160;
    private const int CausaleMax = 140;
    private const long AmountMax = 99_999_999_999;
    private const int InstallmentsMin = 2;
    private const int InstallmentsMax = 60;

    /// <summary>Initializes a new instance of the <see cref="CreatePagoPaDebtPositionCommandValidator"/> class.</summary>
    public CreatePagoPaDebtPositionCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(CreatePagoPaDebtPositionCommand command, ValidationContext<CreatePagoPaDebtPositionCommand> context)
    {
        var fromInvoice = command.InvoiceId is not null;
        if (command.ConfigId is null)
        {
            context.AddFailure("config_id", "The config id field is required.");
        }

        var fiscalCode = new Optional<string?>(command.DebtorFiscalCode);
        PagoPaRules.Text(context, "debtor_fiscal_code", fiscalCode, FiscalCodeMax, required: false, creating: true);
        PagoPaRules.Pattern(context, "debtor_fiscal_code", fiscalCode, PagoPaPatterns.DebtorFiscalCode);
        PagoPaRules.Text(context, "debtor_full_name", new Optional<string?>(command.DebtorFullName), NameMax, required: !fromInvoice && command.CustomerId is null, creating: true);
        PagoPaRules.Text(context, "causale", new Optional<string?>(command.Causale), CausaleMax, required: false, creating: true);
        if (command.AmountCents is null && !fromInvoice)
        {
            context.AddFailure("amount_cents", "The amount cents field is required.");
        }

        _ = PagoPaRules.Cents(context, "amount_cents", command.AmountCents, AmountMax);
        if (command.DueDate is null && !fromInvoice)
        {
            context.AddFailure("due_date", "The due date field is required.");
        }

        if (command.ValidityDate is { } validity && command.DueDate is { } due && validity < due)
        {
            context.AddFailure("validity_date", "The validity date field must be a date after or equal to due date.");
        }

        CheckInstallments(context, command.Installments);
        PagoPaRules.Splits(context, "splits", command.Splits);
    }

    private static void CheckInstallments(ValidationContext<CreatePagoPaDebtPositionCommand> context, IReadOnlyList<PagoPaInstallmentInput>? plan)
    {
        if (plan is null)
        {
            return;
        }

        if (plan.Count is < InstallmentsMin or > InstallmentsMax)
        {
            context.AddFailure("installments", string.Create(CultureInfo.InvariantCulture, $"The installments field must have between {InstallmentsMin} and {InstallmentsMax} items."));
        }

        for (var index = 0; index < plan.Count; index++)
        {
            var key = string.Create(CultureInfo.InvariantCulture, $"installments.{index}");
            if (plan[index].AmountCents.Value is null)
            {
                context.AddFailure(key + ".amount_cents", $"The {PagoPaRules.Label(key)} amount cents field is required.");
            }

            _ = PagoPaRules.Cents(context, key + ".amount_cents", plan[index].AmountCents.Value, AmountMax);
            if (plan[index].DueDate.Value is null)
            {
                context.AddFailure(key + ".due_date", $"The {PagoPaRules.Label(key)} due date field is required.");
            }
        }
    }
}

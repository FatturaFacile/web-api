// <copyright file="SaveLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="SaveLineCommand"/>.</summary>
public sealed class SaveLineCommandValidator : AbstractValidator<SaveLineCommand>
{
    private const decimal MaxAmount = 9_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SaveLineCommandValidator"/> class.</summary>
    public SaveLineCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var input = command.Input;
            if (input.ExpenseDate is null)
            {
                context.AddFailure("expense_date", "The expense date field is required.");
            }

            if (input.CategoryId is null)
            {
                context.AddFailure("category_id", "The category id field is required.");
            }
            else if (input.CategoryId == Guid.Empty)
            {
                context.AddFailure("category_id", "The category id field must be a valid UUID.");
            }

            Merchant(input, context);
            Amount(input, context);
            Vat(input, context);
            if (string.IsNullOrEmpty(input.PaymentMethod))
            {
                context.AddFailure("payment_method", "The payment method field is required.");
            }
            else if (!ExpensePaymentMethods.All.Contains(input.PaymentMethod, StringComparer.Ordinal))
            {
                context.AddFailure("payment_method", "The selected payment method is invalid.");
            }

            Identifier(input.CorporateCardTransactionId, "corporate_card_transaction_id", context);
            Identifier(input.ProjectId, "project_id", context);
            Identifier(input.ReceiptId, "receipt_id", context);
            if (input.ExchangeRate is <= 0m)
            {
                context.AddFailure("exchange_rate", "The exchange rate field must be greater than 0.");
            }
        });
    }

    private static void Identifier(Guid? value, string field, ValidationContext<SaveLineCommand> context)
    {
        if (value == Guid.Empty)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be a valid UUID.");
        }
    }

    private static void Merchant(ExpenseLineInput input, ValidationContext<SaveLineCommand> context)
    {
        if (string.IsNullOrWhiteSpace(input.MerchantName))
        {
            context.AddFailure("merchant_name", "The merchant name field is required.");
        }
        else if (input.MerchantName.Length > 200)
        {
            context.AddFailure("merchant_name", "The merchant name field must not be greater than 200 characters.");
        }

        if (input.MerchantTaxId is { Length: > 40 })
        {
            context.AddFailure("merchant_tax_id", "The merchant tax id field must not be greater than 40 characters.");
        }

        if (input.Description is { Length: > 500 })
        {
            context.AddFailure("description", "The description field must not be greater than 500 characters.");
        }
    }

    private static void Amount(ExpenseLineInput input, ValidationContext<SaveLineCommand> context)
    {
        if (input.OriginalAmount is null)
        {
            context.AddFailure("original_amount", "The original amount field is required.");
        }
        else if (input.OriginalAmount <= 0m)
        {
            context.AddFailure("original_amount", "The original amount field must be greater than 0.");
        }
        else if (input.OriginalAmount > MaxAmount)
        {
            context.AddFailure("original_amount", "The original amount field must not be greater than 9999999999.");
        }

        if (string.IsNullOrWhiteSpace(input.OriginalCurrency))
        {
            context.AddFailure("original_currency", "The original currency field is required.");
        }
        else if (input.OriginalCurrency.Trim().Length != 3)
        {
            context.AddFailure("original_currency", "The original currency field must be 3 characters.");
        }
    }

    private static void Vat(ExpenseLineInput input, ValidationContext<SaveLineCommand> context)
    {
        if (input.VatRate is < 0m or > 100m)
        {
            context.AddFailure("vat_rate", "The vat rate field must be between 0 and 100.");
        }

        if (input.VatAmount is < 0m)
        {
            context.AddFailure("vat_amount", "The vat amount field must be at least 0.");
        }
    }
}

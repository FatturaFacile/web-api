// <copyright file="RecordImpairmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="RecordImpairmentCommand"/>.</summary>
public sealed class RecordImpairmentCommandValidator : AbstractValidator<RecordImpairmentCommand>
{
    private const decimal MaxAmount = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="RecordImpairmentCommandValidator"/> class.</summary>
    public RecordImpairmentCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(RecordImpairmentCommand command, ValidationContext<RecordImpairmentCommand> context)
    {
        if (command.Amount is null)
        {
            TransferPricingChecks.Missing(context, "amount");
        }

        if (string.IsNullOrWhiteSpace(command.Reason))
        {
            TransferPricingChecks.Missing(context, "reason");
        }

        TransferPricingChecks.MaxLength(context, "reason", command.Reason, 255);
        TransferPricingChecks.Range(context, "amount", command.Amount, -MaxAmount, MaxAmount);
        TransferPricingChecks.Range(context, "fiscal_year", command.FiscalYear, 2000m, 2100m);
    }
}

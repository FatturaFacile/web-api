// <copyright file="CreateJournalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="CreateJournalCommand"/>.</summary>
public sealed class CreateJournalCommandValidator : AbstractValidator<CreateJournalCommand>
{
    private const int MaxLines = 200;
    private const decimal MaxAmount = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateJournalCommandValidator"/> class.</summary>
    public CreateJournalCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(CreateJournalCommand command, ValidationContext<CreateJournalCommand> context)
    {
        if (string.IsNullOrWhiteSpace(command.Description))
        {
            TransferPricingChecks.Missing(context, "description");
        }

        TransferPricingChecks.MaxLength(context, "description", command.Description, 255);
        TransferPricingChecks.MaxLength(context, "rationale", command.Rationale, 2000);
        if (command.Lines is not { Count: > 0 } lines)
        {
            TransferPricingChecks.Missing(context, "lines");
            return;
        }

        if (lines.Count > MaxLines)
        {
            context.AddFailure("lines", "The lines field must not have more than 200 items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (string.IsNullOrWhiteSpace(lines[index].AccountCode))
            {
                TransferPricingChecks.Missing(context, prefix + "account_code");
            }

            TransferPricingChecks.MaxLength(context, prefix + "account_code", lines[index].AccountCode, 20);
            TransferPricingChecks.Range(context, prefix + "debit", lines[index].Debit, 0m, MaxAmount);
            TransferPricingChecks.Range(context, prefix + "credit", lines[index].Credit, 0m, MaxAmount);
        }
    }
}

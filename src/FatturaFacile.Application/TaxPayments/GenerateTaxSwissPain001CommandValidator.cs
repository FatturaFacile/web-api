// <copyright file="GenerateTaxSwissPain001CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="GenerateTaxSwissPain001Command"/>.</summary>
public sealed class GenerateTaxSwissPain001CommandValidator : AbstractValidator<GenerateTaxSwissPain001Command>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateTaxSwissPain001CommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public GenerateTaxSwissPain001CommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            TaxPaymentChecks.OneOf(context, "version", command.Version, [Pain001Builder.Version03, Pain001Builder.Version09]);
            if (command.InstallmentIds is { Count: 0 })
            {
                context.AddFailure("installment_ids", "The installment ids field must have at least 1 item.");
            }

            if (command.ExecutionDate is { } date && date < DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            {
                context.AddFailure("execution_date", "The execution date must be a date after or equal to today.");
            }
        });
    }
}

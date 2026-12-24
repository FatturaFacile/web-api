// <copyright file="CompileTaxF24CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="CompileTaxF24Command"/>.</summary>
public sealed class CompileTaxF24CommandValidator : AbstractValidator<CompileTaxF24Command>
{
    /// <summary>Initializes a new instance of the <see cref="CompileTaxF24CommandValidator"/> class.</summary>
    public CompileTaxF24CommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(CompileTaxF24Command command, ValidationContext<CompileTaxF24Command> context)
    {
        if (command.Year is not (>= 2000 and <= 2100))
        {
            context.AddFailure("year", "The year field must be between 2000 and 2100.");
        }

        TaxPaymentChecks.OneOf(context, "period_type", command.PeriodType, TaxF24Compiler.PeriodTypes, required: true);
        var max = string.Equals(command.PeriodType, TaxF24Compiler.Quarter, StringComparison.Ordinal) ? 4 : 12;
        if (command.Period is not { } period || period < 1 || period > max)
        {
            context.AddFailure("period", string.Create(CultureInfo.InvariantCulture, $"The period field must be between 1 and {max}."));
        }

        if (command.Sources is not { Count: > 0 } sources)
        {
            context.AddFailure("sources", "The sources field is required.");
        }
        else
        {
            for (var index = 0; index < sources.Count; index++)
            {
                TaxPaymentChecks.OneOf(context, string.Create(CultureInfo.InvariantCulture, $"sources.{index}"), sources[index], TaxF24Compiler.Sources, required: true);
            }
        }

        TaxPaymentChecks.OneOf(context, "model_type", command.ModelType, TaxF24ModelTypes.All);
    }
}

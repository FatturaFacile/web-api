// <copyright file="SubmitOwnRfqQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SubmitOwnRfqQuoteCommand"/>.</summary>
public sealed class SubmitOwnRfqQuoteCommandValidator : AbstractValidator<SubmitOwnRfqQuoteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitOwnRfqQuoteCommandValidator"/> class.</summary>
    public SubmitOwnRfqQuoteCommandValidator()
    {
        _ = RuleFor(c => c.Input).NotNull();
        _ = When(
            c => c.Input is not null,
            () =>
            {
                _ = RuleFor(c => c.Input.QuoteReference).MaximumLength(100);
                _ = RuleFor(c => c.Input.Notes).MaximumLength(2000);
                _ = RuleFor(c => c.Input.LeadTimeDays).InclusiveBetween(0, 730);
                _ = RuleFor(c => c.Input.Lines).NotEmpty().Must(l => l is null || l.Count <= 200);
                _ = RuleForEach(c => c.Input.Lines).ChildRules(line =>
                {
                    _ = line.RuleFor(l => l.RfqLineId).NotEmpty();
                    _ = line.RuleFor(l => l.UnitPrice).NotNull().InclusiveBetween(0m, 999_999_999m);
                    _ = line.RuleFor(l => l.Quantity).GreaterThan(0m).LessThanOrEqualTo(999_999_999m);
                    _ = line.RuleFor(l => l.TaxRate).InclusiveBetween(0m, 100m);
                    _ = line.RuleFor(l => l.LeadTimeDays).InclusiveBetween(0, 730);
                });
            });
    }
}

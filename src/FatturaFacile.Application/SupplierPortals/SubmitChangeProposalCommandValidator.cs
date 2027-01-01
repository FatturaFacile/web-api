// <copyright file="SubmitChangeProposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SubmitChangeProposalCommand"/>.</summary>
public sealed class SubmitChangeProposalCommandValidator : AbstractValidator<SubmitChangeProposalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitChangeProposalCommandValidator"/> class.</summary>
    public SubmitChangeProposalCommandValidator()
    {
        const decimal Max = 999_999_999m;
        _ = RuleFor(c => c.Input.HeaderNote).MaximumLength(2000);
        _ = RuleFor(c => c.Input.Lines).NotEmpty().Must(lines => lines is null || lines.Count <= 200);
        _ = RuleFor(c => c.Input.Lines)
            .Must(lines => lines is null || lines.Select(l => l.PurchaseOrderLineId).ToHashSet().Count == lines.Count);
        _ = RuleForEach(c => c.Input.Lines).ChildRules(line =>
        {
            _ = line.RuleFor(l => l.PurchaseOrderLineId).NotEmpty();
            _ = line.RuleFor(l => l.Quantity).GreaterThan(0m).LessThanOrEqualTo(Max).PrecisionScale(18, 4, ignoreTrailingZeros: true);
            _ = line.RuleFor(l => l.UnitPrice).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(Max).PrecisionScale(18, 4, ignoreTrailingZeros: true);
            _ = line.RuleFor(l => l.Note).MaximumLength(1000);
        });
    }
}

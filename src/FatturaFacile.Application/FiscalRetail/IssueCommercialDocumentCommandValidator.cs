// <copyright file="IssueCommercialDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="IssueCommercialDocumentCommand"/>.</summary>
public sealed class IssueCommercialDocumentCommandValidator : AbstractValidator<IssueCommercialDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IssueCommercialDocumentCommandValidator"/> class.</summary>
    public IssueCommercialDocumentCommandValidator()
    {
        _ = RuleFor(c => c.PaymentMethod).MaximumLength(30).OverridePropertyName("payment_method");
        _ = RuleFor(c => c.Lines).NotEmpty().When(c => c.PosSaleId is null).OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines!.Count).LessThanOrEqualTo(500).When(c => c.Lines is not null).OverridePropertyName("lines");
        _ = RuleForEach(c => c.Lines).NotNull().SetValidator(new CommercialDocumentLineInputValidator()).OverridePropertyName("lines");
    }
}

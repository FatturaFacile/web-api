// <copyright file="CommercialDocumentReturnLineInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="CommercialDocumentReturnLineInput"/>.</summary>
public sealed class CommercialDocumentReturnLineInputValidator : AbstractValidator<CommercialDocumentReturnLineInput>
{
    /// <summary>Initializes a new instance of the <see cref="CommercialDocumentReturnLineInputValidator"/> class.</summary>
    public CommercialDocumentReturnLineInputValidator()
    {
        _ = RuleFor(l => l.LineId).NotEmpty().OverridePropertyName("line_id");
        _ = RuleFor(l => l.Quantity).NotNull().GreaterThan(0m).OverridePropertyName("quantity");
    }
}

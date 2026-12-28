// <copyright file="ReturnCommercialDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="ReturnCommercialDocumentCommand"/>.</summary>
public sealed class ReturnCommercialDocumentCommandValidator : AbstractValidator<ReturnCommercialDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReturnCommercialDocumentCommandValidator"/> class.</summary>
    public ReturnCommercialDocumentCommandValidator()
    {
        _ = RuleForEach(c => c.Lines).NotNull().SetValidator(new CommercialDocumentReturnLineInputValidator()).OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines)
            .Must(l => l?.OfType<CommercialDocumentReturnLineInput>().GroupBy(x => x.LineId).All(g => !g.Skip(1).Any()) != false)
            .OverridePropertyName("lines");
    }
}

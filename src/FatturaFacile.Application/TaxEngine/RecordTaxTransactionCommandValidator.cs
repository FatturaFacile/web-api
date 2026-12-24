// <copyright file="RecordTaxTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="RecordTaxTransactionCommand"/>; the errors of the line keep the names of its fields.</summary>
public sealed class RecordTaxTransactionCommandValidator : AbstractValidator<RecordTaxTransactionCommand>
{
    private static readonly string[] DocumentTypes = ["invoice", "credit_note"];

    /// <summary>Initializes a new instance of the <see cref="RecordTaxTransactionCommandValidator"/> class.</summary>
    public RecordTaxTransactionCommandValidator()
    {
        var lineValidator = new DetermineTaxTreatmentCommandValidator();
        _ = RuleFor(c => c.Line).Custom((line, context) =>
        {
            foreach (var failure in lineValidator.Validate(line).Errors)
            {
                context.AddFailure(failure);
            }
        });
        _ = RuleFor(c => c.DocumentNumber).NotEmpty().MaximumLength(60);
        _ = RuleFor(c => c.DocumentType)
            .Must(v => DocumentTypes.Contains(v, StringComparer.Ordinal))
            .When(c => !string.IsNullOrEmpty(c.DocumentType))
            .WithMessage("The selected document type is invalid.");
    }
}

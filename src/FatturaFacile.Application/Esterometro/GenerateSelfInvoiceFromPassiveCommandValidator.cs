// <copyright file="GenerateSelfInvoiceFromPassiveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FluentValidation;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of the options of <see cref="GenerateSelfInvoiceFromPassiveCommand"/>.</summary>
public sealed class GenerateSelfInvoiceFromPassiveCommandValidator : AbstractValidator<GenerateSelfInvoiceFromPassiveCommand>
{
    private const decimal MaxPercent = 100m;

    /// <summary>Initializes a new instance of the <see cref="GenerateSelfInvoiceFromPassiveCommandValidator"/> class.</summary>
    public GenerateSelfInvoiceFromPassiveCommandValidator()
    {
        _ = RuleFor(c => c.DocumentType)
            .Must(t => SelfInvoiceDocumentTypes.All.Contains(t, StringComparer.Ordinal)).When(c => c.DocumentType is not null)
            .WithMessage("The selected document type is invalid.")
            .OverridePropertyName("document_type");
        _ = RuleFor(c => c.TransactionNature)
            .Must(n => TransactionNatures.All.Contains(n, StringComparer.Ordinal)).When(c => c.TransactionNature is not null)
            .WithMessage("The selected transaction nature is invalid.")
            .OverridePropertyName("transaction_nature");
        _ = RuleFor(c => c.RegularizationTrigger)
            .Must(t => SelfInvoiceDeadlines.Triggers.Contains(t, StringComparer.Ordinal)).When(c => c.RegularizationTrigger is not null)
            .WithMessage("The selected regularization trigger is invalid.")
            .OverridePropertyName("regularization_trigger");
        _ = RuleFor(c => c.ExchangeRate).GreaterThan(0m).When(c => c.ExchangeRate is not null).WithMessage("The exchange rate field must be greater than 0.").OverridePropertyName("exchange_rate");
        _ = RuleFor(c => c.VatRate).InclusiveBetween(0m, MaxPercent).When(c => c.VatRate is not null).WithMessage("The vat rate field must be between 0 and 100.").OverridePropertyName("vat_rate");
        _ = RuleFor(c => c.DeductibilityPercent).InclusiveBetween(0m, MaxPercent).When(c => c.DeductibilityPercent is not null).WithMessage("The deductibility percent field must be between 0 and 100.").OverridePropertyName("deductibility_percent");
        _ = RuleFor(c => c.OverrideReason).MaximumLength(500).WithMessage("The override reason field must not be greater than 500 characters.").OverridePropertyName("override_reason");
        _ = RuleFor(c => c.Notes).MaximumLength(2000).WithMessage("The notes field must not be greater than 2000 characters.").OverridePropertyName("notes");
    }
}

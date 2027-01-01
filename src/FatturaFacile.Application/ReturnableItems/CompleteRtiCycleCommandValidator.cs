// <copyright file="CompleteRtiCycleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates an outcome.</summary>
public sealed class CompleteRtiCycleCommandValidator : AbstractValidator<CompleteRtiCycleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteRtiCycleCommandValidator"/> class.</summary>
    public CompleteRtiCycleCommandValidator()
    {
        _ = RuleFor(c => c.Input.Outcome).NotEmpty().Must(v => RtiVocabulary.Among(v, RtiVocabulary.Passed, RtiVocabulary.FailedQuarantined)).OverridePropertyName("outcome");
        _ = RuleFor(c => c.Input.CertificateNumber).MaximumLength(80).OverridePropertyName("certificate_number");
        _ = RuleFor(c => c.Input.PerformedBy).MaximumLength(160).OverridePropertyName("performed_by");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}

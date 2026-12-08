// <copyright file="RecordCorrispettiviCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Bridge;

/// <summary>
/// Validates <see cref="RecordCorrispettiviCommand"/> (Laravel "RegisterBridgeRequest").
/// </summary>
public sealed class RecordCorrispettiviCommandValidator : AbstractValidator<RecordCorrispettiviCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordCorrispettiviCommandValidator"/> class.
    /// </summary>
    public RecordCorrispettiviCommandValidator()
    {
        _ = RuleFor(c => c.From).NotNull().WithMessage("The from field is required.").OverridePropertyName("from");
        _ = RuleFor(c => c.To)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The to field is required.")
            .Must((command, to) => command.From is not { } from || to >= from).WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}

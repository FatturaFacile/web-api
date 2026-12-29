// <copyright file="MarkChildcareAbsenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="MarkChildcareAbsenceCommand"/>.</summary>
public sealed class MarkChildcareAbsenceCommandValidator : AbstractValidator<MarkChildcareAbsenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MarkChildcareAbsenceCommandValidator"/> class.</summary>
    public MarkChildcareAbsenceCommandValidator()
    {
        _ = RuleFor(x => x.ChildId).NotNull();
        _ = RuleFor(x => x.Date).NotNull();
        _ = RuleFor(x => x.Reason).NotEmpty();
        _ = RuleFor(x => x.Reason).Must(reason => reason is null || ChildcareVocabulary.AbsenceReasons.Contains(reason, StringComparer.Ordinal)).WithMessage("The selected reason is invalid.");
    }
}

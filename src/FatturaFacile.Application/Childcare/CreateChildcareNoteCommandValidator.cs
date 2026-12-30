// <copyright file="CreateChildcareNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareNoteCommand"/>.</summary>
public sealed class CreateChildcareNoteCommandValidator : AbstractValidator<CreateChildcareNoteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareNoteCommandValidator"/> class.</summary>
    public CreateChildcareNoteCommandValidator()
    {
        _ = RuleFor(x => x.ChildId).NotNull();
        _ = RuleFor(x => x.Date).NotNull();
        _ = RuleFor(x => x.Category).NotEmpty();
        _ = RuleFor(x => x.Category).Must(category => category is null || ChildcareVocabulary.NoteCategories.Contains(category, StringComparer.Ordinal)).WithMessage("The selected category is invalid.");
        _ = RuleFor(x => x.Body).NotEmpty().MaximumLength(5000);
    }
}

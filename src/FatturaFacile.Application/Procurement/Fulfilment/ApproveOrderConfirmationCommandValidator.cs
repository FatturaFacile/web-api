// <copyright file="ApproveOrderConfirmationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates the approval of a supplier confirmation (Laravel "ApprovePurchaseOrderConfirmationRequest").
/// </summary>
public sealed class ApproveOrderConfirmationCommandValidator : AbstractValidator<ApproveOrderConfirmationCommand>
{
    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveOrderConfirmationCommandValidator"/> class.
    /// </summary>
    public ApproveOrderConfirmationCommandValidator()
    {
        _ = RuleFor(c => c.Notes)
            .MaximumLength(NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }
}

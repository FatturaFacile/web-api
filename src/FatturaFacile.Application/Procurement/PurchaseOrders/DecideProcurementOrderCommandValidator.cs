// <copyright file="DecideProcurementOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Validates the optional fields of an approve or reject request (Laravel "WorkflowActionRequest").
/// </summary>
public sealed class DecideProcurementOrderCommandValidator : AbstractValidator<DecideProcurementOrderCommand>
{
    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="DecideProcurementOrderCommandValidator"/> class.
    /// </summary>
    public DecideProcurementOrderCommandValidator()
    {
        _ = RuleFor(c => c.Input.Reason.Value)
            .MaximumLength(ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 1000 characters.")
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.Input.Notes.Value)
            .MaximumLength(NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }
}

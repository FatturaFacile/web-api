// <copyright file="AssignPpeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Validates the handing out of an item.
/// </summary>
public sealed class AssignPpeCommandValidator : AbstractValidator<AssignPpeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AssignPpeCommandValidator"/> class.
    /// </summary>
    public AssignPpeCommandValidator()
    {
        _ = RuleFor(c => c.ParticipantId)
            .NotNull()
            .WithMessage("The participant id field is required.")
            .OverridePropertyName("participant_id");
        _ = RuleFor(c => c.Barcode)
            .NotEmpty()
            .WithMessage("The barcode field is required.")
            .MaximumLength(PpeAsset.SerialCodeMaxLength)
            .WithMessage("The barcode field must not be greater than 60 characters.")
            .OverridePropertyName("barcode");
    }
}

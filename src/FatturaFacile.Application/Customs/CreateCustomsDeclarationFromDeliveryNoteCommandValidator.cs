// <copyright file="CreateCustomsDeclarationFromDeliveryNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs;

/// <summary>Validates <see cref="CreateCustomsDeclarationFromDeliveryNoteCommand"/>.</summary>
public sealed class CreateCustomsDeclarationFromDeliveryNoteCommandValidator : AbstractValidator<CreateCustomsDeclarationFromDeliveryNoteCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCustomsDeclarationFromDeliveryNoteCommandValidator"/> class.</summary>
    public CreateCustomsDeclarationFromDeliveryNoteCommandValidator()
    {
        _ = RuleFor(c => c).Custom(static (command, context) =>
        {
            if (command.DeliveryNoteId.Value is null)
            {
                CustomsChecks.Required(context, "delivery_note_id");
            }

            if (!command.DeclarationType.HasValue)
            {
                CustomsChecks.Required(context, "declaration_type");
            }

            CustomsChecks.OneOf(context, "declaration_type", command.DeclarationType, CustomsDeclarationTypes.All);
        });
    }
}

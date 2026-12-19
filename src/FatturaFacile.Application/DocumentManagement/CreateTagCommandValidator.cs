// <copyright file="CreateTagCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CreateTagCommand"/>.</summary>
public sealed class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTagCommandValidator"/> class.</summary>
    public CreateTagCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Name))
            {
                context.AddFailure("name", "The name field is required.");
            }

            DmsUploadRules.MaxLength(command.Name, "name", 80, context);
            DmsUploadRules.MaxLength(command.Color, "color", 20, context);
        });
    }
}

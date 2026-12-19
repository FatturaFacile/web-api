// <copyright file="ConfirmExtractionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="ConfirmExtractionCommand"/>.</summary>
public sealed class ConfirmExtractionCommandValidator : AbstractValidator<ConfirmExtractionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConfirmExtractionCommandValidator"/> class.</summary>
    public ConfirmExtractionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Fields is null)
            {
                context.AddFailure("fields", "The fields field is required.");
                return;
            }

            foreach (var (name, value) in command.Fields)
            {
                var field = $"fields.{name}";
                if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                {
                    context.AddFailure("fields", "The fields field has an invalid name.");
                }

                DmsUploadRules.MaxLength(value, field, 255, context);
            }
        });
    }
}

// <copyright file="CreatePreservationPackageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="CreatePreservationPackageCommand"/>.</summary>
public sealed class CreatePreservationPackageCommandValidator : AbstractValidator<CreatePreservationPackageCommand>
{
    /// <summary>The longest name.</summary>
    public const int MaxNameLength = 200;

    /// <summary>Initializes a new instance of the <see cref="CreatePreservationPackageCommandValidator"/> class.</summary>
    public CreatePreservationPackageCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.DocumentClass))
            {
                context.AddFailure("document_class", "The document class field is required.");
            }
            else if (!PreservationDocumentClasses.All.Contains(command.DocumentClass, StringComparer.Ordinal))
            {
                context.AddFailure("document_class", "The selected document class is invalid.");
            }

            if (string.IsNullOrWhiteSpace(command.Name))
            {
                context.AddFailure("name", "The name field is required.");
            }
            else if (command.Name.Length > MaxNameLength)
            {
                context.AddFailure("name", $"The name field must not be greater than {MaxNameLength} characters.");
            }

            if (command.PeriodFrom is { } from && command.PeriodTo is { } to && to < from)
            {
                context.AddFailure("period_to", "The period to field must be a date after or equal to period from.");
            }
        });
    }
}

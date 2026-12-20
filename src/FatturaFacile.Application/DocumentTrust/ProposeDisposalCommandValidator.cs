// <copyright file="ProposeDisposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="ProposeDisposalCommand"/>.</summary>
public sealed class ProposeDisposalCommandValidator : AbstractValidator<ProposeDisposalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ProposeDisposalCommandValidator"/> class.</summary>
    public ProposeDisposalCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.PackageId is null)
            {
                context.AddFailure("package_id", "The package id field is required.");
            }
            else if (command.PackageId == Guid.Empty)
            {
                context.AddFailure("package_id", "The package id field must be a valid UUID.");
            }

            TrustNoteRules.Check(command.Note, context);
        });
    }
}

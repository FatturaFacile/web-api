// <copyright file="CreateFolderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CreateFolderCommand"/>.</summary>
public sealed class CreateFolderCommandValidator : AbstractValidator<CreateFolderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateFolderCommandValidator"/> class.</summary>
    public CreateFolderCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            FolderRoleRules.CheckName(command.Name, context);
            FolderRoleRules.CheckRoles(command.AccessRoles, context);
            if (command.ParentId == Guid.Empty)
            {
                context.AddFailure("parent_id", "The parent id field must be a valid UUID.");
            }
        });
    }
}

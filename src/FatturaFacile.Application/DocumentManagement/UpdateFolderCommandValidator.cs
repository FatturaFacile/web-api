// <copyright file="UpdateFolderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="UpdateFolderCommand"/>.</summary>
public sealed class UpdateFolderCommandValidator : AbstractValidator<UpdateFolderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateFolderCommandValidator"/> class.</summary>
    public UpdateFolderCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            FolderRoleRules.CheckName(command.Name, context);
            if (command.AccessRoles.HasValue)
            {
                FolderRoleRules.CheckRoles(command.AccessRoles.Value, context);
            }

            if (command.ParentId.HasValue && command.ParentId.Value == Guid.Empty)
            {
                context.AddFailure("parent_id", "The parent id field must be a valid UUID.");
            }
        });
    }
}

// <copyright file="CommitRegistryImportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>The rules of a confirmation.</summary>
public sealed class CommitRegistryImportCommandValidator : AbstractValidator<CommitRegistryImportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CommitRegistryImportCommandValidator"/> class.</summary>
    public CommitRegistryImportCommandValidator()
    {
        _ = RuleFor(x => x.OnDuplicate)
            .Must(v => string.IsNullOrEmpty(v) || string.Equals(v, RegistryImportRules.Skip, StringComparison.Ordinal) || string.Equals(v, RegistryImportRules.Update, StringComparison.Ordinal))
            .WithMessage("The selected on_duplicate is not valid.")
            .OverridePropertyName("on_duplicate");
    }
}

// <copyright file="ScimCreateUserCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Validates <see cref="ScimCreateUserCommand"/>.
/// </summary>
public sealed class ScimCreateUserCommandValidator : AbstractValidator<ScimCreateUserCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScimCreateUserCommandValidator"/> class.
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3366:\"this\" should not be exposed from constructors", Justification = "The validator only registers rules on itself; the rule builder does not use the instance before construction completes.")]
    public ScimCreateUserCommandValidator()
    {
        ScimUserDraftValidator.AddRules(this, c => c.User);
    }
}

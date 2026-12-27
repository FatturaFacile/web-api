// <copyright file="AttachRecordTagCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="AttachRecordTagCommand"/>.</summary>
public sealed class AttachRecordTagCommandValidator : AbstractValidator<AttachRecordTagCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AttachRecordTagCommandValidator"/> class.</summary>
    public AttachRecordTagCommandValidator()
    {
        _ = RuleFor(c => c.Input.Name).NotEmpty().OverridePropertyName("name").When(c => c.Input.TagId is null);
        _ = RuleFor(c => c.Input.Name).MaximumLength(CollabTag.NameMaxLength).OverridePropertyName("name");
    }
}

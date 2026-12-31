// <copyright file="UpdateToolDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools;

/// <summary>Validates <see cref="UpdateToolDocumentCommand"/>.</summary>
public sealed class UpdateToolDocumentCommandValidator : ToolDocumentValidator<UpdateToolDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateToolDocumentCommandValidator"/> class.</summary>
    public UpdateToolDocumentCommandValidator()
        : base(c => c.Input)
    {
        _ = RuleFor(c => c.Input.LockVersion).NotNull().OverridePropertyName("lock_version");
    }
}

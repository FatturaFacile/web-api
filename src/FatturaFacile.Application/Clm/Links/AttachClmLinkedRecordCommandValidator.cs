// <copyright file="AttachClmLinkedRecordCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FluentValidation;

namespace FatturaFacile.Application.Clm.Links;

/// <summary>
/// Validates <see cref="AttachClmLinkedRecordCommand"/> (Laravel "AttachClmLinkedRecordRequest").
/// </summary>
public sealed class AttachClmLinkedRecordCommandValidator : AbstractValidator<AttachClmLinkedRecordCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AttachClmLinkedRecordCommandValidator"/> class.
    /// </summary>
    public AttachClmLinkedRecordCommandValidator()
    {
        _ = RuleFor(c => c.ModuleCode).NotEmpty().Must(code => code is null || ClmLinkedModules.All.Contains(code, StringComparer.Ordinal))
            .WithMessage("The selected module code is invalid.");
        _ = RuleFor(c => c.LinkedEntityId).NotNull();
    }
}

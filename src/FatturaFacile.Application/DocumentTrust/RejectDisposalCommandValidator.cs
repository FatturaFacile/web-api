// <copyright file="RejectDisposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="RejectDisposalCommand"/>.</summary>
public sealed class RejectDisposalCommandValidator : AbstractValidator<RejectDisposalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectDisposalCommandValidator"/> class.</summary>
    public RejectDisposalCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => TrustNoteRules.Check(command.Note, context));
    }
}

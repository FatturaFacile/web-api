// <copyright file="ApproveDisposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="ApproveDisposalCommand"/>.</summary>
public sealed class ApproveDisposalCommandValidator : AbstractValidator<ApproveDisposalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveDisposalCommandValidator"/> class.</summary>
    public ApproveDisposalCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => TrustNoteRules.Check(command.Note, context));
    }
}

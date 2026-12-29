// <copyright file="ResolveDeadlineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Rules of the resolution of a deadline.
/// </summary>
public sealed class ResolveDeadlineCommandValidator : AbstractValidator<ResolveDeadlineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResolveDeadlineCommandValidator"/> class.</summary>
    public ResolveDeadlineCommandValidator()
    {
        _ = RuleFor(c => c.ResolutionNote).MaximumLength(2000);
    }
}

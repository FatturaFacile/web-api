// <copyright file="ReceiveDataSubjectRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Validates <see cref="ReceiveDataSubjectRequestCommand"/>.</summary>
public sealed class ReceiveDataSubjectRequestCommandValidator : AbstractValidator<ReceiveDataSubjectRequestCommand>
{
    private static readonly string[] Kinds = ["access", "rectification", "erasure", "portability", "restriction", "objection"];

    /// <summary>Initializes a new instance of the <see cref="ReceiveDataSubjectRequestCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public ReceiveDataSubjectRequestCommandValidator(TimeProvider timeProvider)
    {
        _ = RuleFor(x => x.Kind).NotEmpty().Must(kind => Kinds.Contains(kind, StringComparer.Ordinal)).WithMessage("The selected kind is invalid.");
        _ = RuleFor(x => x.RequesterName).NotEmpty().MaximumLength(255);
        _ = RuleFor(x => x.RequesterContact).MaximumLength(255);
        _ = RuleFor(x => x.Details).MaximumLength(10000);
        _ = RuleFor(x => x.ReceivedAt).Must(at => at is null || at <= timeProvider.GetUtcNow()).WithMessage("The date must not be in the future.");
    }
}

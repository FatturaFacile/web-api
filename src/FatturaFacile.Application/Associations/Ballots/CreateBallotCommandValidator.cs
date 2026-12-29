// <copyright file="CreateBallotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Validates <see cref="CreateBallotCommand"/>.</summary>
public sealed class CreateBallotCommandValidator : AbstractValidator<CreateBallotCommand>
{
    private static readonly string[] Rules = ["simple", "absolute", "qualified"];

    /// <summary>Initializes a new instance of the <see cref="CreateBallotCommandValidator"/> class.</summary>
    public CreateBallotCommandValidator()
    {
        _ = RuleFor(x => x.Question).NotEmpty().MaximumLength(500).OverridePropertyName("question");
        _ = RuleFor(x => x.Options)
            .Must(options => options!.Count is >= 2 and <= 20
                && options.All(o => o is { Length: > 0 and <= 100 })
                && options.ToHashSet(StringComparer.Ordinal).Count == options.Count)
            .WithMessage("Between 2 and 20 different options are required.")
            .When(x => x.Options is not null)
            .OverridePropertyName("options");
        _ = RuleFor(x => x.MajorityRule)
            .Must(v => Rules.Contains(v, StringComparer.Ordinal))
            .When(x => x.MajorityRule is not null)
            .OverridePropertyName("majority_rule");
        _ = RuleFor(x => x.QualifiedPercent)
            .NotNull()
            .When(x => string.Equals(x.MajorityRule, "qualified", StringComparison.Ordinal))
            .OverridePropertyName("qualified_percent");
        _ = RuleFor(x => x.QualifiedPercent).GreaterThan(0m).LessThanOrEqualTo(100m).OverridePropertyName("qualified_percent");
    }
}

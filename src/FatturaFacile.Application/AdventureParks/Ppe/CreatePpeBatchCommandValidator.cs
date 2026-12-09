// <copyright file="CreatePpeBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Validates a batch of items.
/// </summary>
public sealed partial class CreatePpeBatchCommandValidator : PpeFieldsValidator<CreatePpeBatchCommand>
{
    private const int PrefixMaxLength = 30;

    private const int MaxCount = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePpeBatchCommandValidator"/> class.
    /// </summary>
    public CreatePpeBatchCommandValidator()
    {
        RequiredText(c => c.Prefix, "prefix", PrefixMaxLength, _ => true);
        _ = RuleFor(c => c.Prefix.Value)
            .Must(value => string.IsNullOrEmpty(value) || PrefixPattern.IsMatch(value))
            .WithMessage("The prefix field format is invalid.")
            .OverridePropertyName("prefix");
        _ = RuleFor(c => c.Count.Value)
            .NotNull()
            .WithMessage("The count field is required.")
            .OverridePropertyName("count");
        _ = RuleFor(c => c.Count.Value)
            .Must(value => value is null or (>= 1 and <= MaxCount))
            .WithMessage("The count field must be between 1 and 500.")
            .OverridePropertyName("count");
        RequireIdentity(isCreate: true);
    }

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9\-]*\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PrefixPattern { get; }
}

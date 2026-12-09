// <copyright file="GenerateDraftCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Validates <see cref="GenerateDraftCommand"/> (the rules of the Laravel "GenerateDraftRequest").
/// </summary>
public sealed class GenerateDraftCommandValidator : OptionalFieldValidator<GenerateDraftCommand>
{
    /// <summary>The fewest facts a draft needs.</summary>
    public const int MinFacts = 1;

    /// <summary>The most facts a draft may use.</summary>
    public const int MaxFacts = 30;

    /// <summary>The most characters of a fact.</summary>
    public const int MaxFactLength = 500;

    /// <summary>The most characters of the extra instruction.</summary>
    public const int MaxInstructionLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateDraftCommandValidator"/> class.
    /// </summary>
    public GenerateDraftCommandValidator()
    {
        RequiredChoice(c => c.Purpose, "purpose", DraftGenerationService.Purposes, _ => true);
        RequiredChoice(c => c.Language, "language", DraftGenerationService.Locales, _ => true);
        Text(c => c.Instructions, "instructions", MaxInstructionLength);
        _ = RuleFor(c => c.Facts.Value)
            .NotNull()
            .WithMessage("The facts field is required.")
            .OverridePropertyName("facts");
        _ = RuleFor(c => c.Facts.Value)
            .Must(facts => facts is null || facts.Count >= MinFacts)
            .WithMessage($"The facts field must have at least {MinFacts.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("facts");
        _ = RuleFor(c => c.Facts.Value)
            .Must(facts => facts is null || facts.Count <= MaxFacts)
            .WithMessage($"The facts field must not have more than {MaxFacts.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("facts");
        _ = RuleFor(c => c.Facts.Value)
            .Custom((facts, context) =>
            {
                if (facts is null)
                {
                    return;
                }

                foreach (var fact in facts.Where(f => f.Value is { Length: > MaxFactLength }))
                {
                    context.AddFailure(
                        "facts." + fact.Key,
                        $"The facts.{fact.Key} field must not be greater than {MaxFactLength.ToString(CultureInfo.InvariantCulture)} characters.");
                }
            });
    }
}

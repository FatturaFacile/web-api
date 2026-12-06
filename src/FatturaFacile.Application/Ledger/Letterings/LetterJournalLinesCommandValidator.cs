// <copyright file="LetterJournalLinesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Validates <see cref="LetterJournalLinesCommand"/> (the inline rules of Laravel "JournalLetteringController@store").
/// </summary>
public sealed class LetterJournalLinesCommandValidator : AbstractValidator<LetterJournalLinesCommand>
{
    /// <summary>
    /// The fewest lines a lettering can group.
    /// </summary>
    public const int MinLines = 2;

    /// <summary>
    /// The most lines a lettering can group.
    /// </summary>
    public const int MaxLines = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="LetterJournalLinesCommandValidator"/> class.
    /// </summary>
    public LetterJournalLinesCommandValidator()
    {
        _ = RuleFor(c => c.JournalLineIds)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The journal line ids field is required.")
            .Must(ids => ids!.Count >= MinLines)
            .WithMessage("The journal line ids field must have at least 2 items.")
            .Must(ids => ids!.Count <= MaxLines)
            .WithMessage("The journal line ids field must not have more than 200 items.")
            .OverridePropertyName("journal_line_ids");
        _ = When(c => c.JournalLineIds is not null, () => RuleFor(c => c.JournalLineIds).Custom(ValidateItems));
    }

    private static void ValidateItems(IReadOnlyList<string>? ids, ValidationContext<LetterJournalLinesCommand> context)
    {
        var seen = new HashSet<Guid>();
        for (var index = 0; index < ids!.Count; index++)
        {
            var key = "journal_line_ids." + index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParseExact(ids[index], "D", out var parsed))
            {
                context.AddFailure(key, "The " + key + " field must be a valid UUID.");
            }
            else if (!seen.Add(parsed))
            {
                context.AddFailure(key, "The " + key + " field has a duplicate value.");
            }
        }
    }
}

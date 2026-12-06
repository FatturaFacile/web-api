// <copyright file="ReceiveGoodsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FluentValidation;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Validates <see cref="ReceiveGoodsCommand"/> with the rules of Laravel "ReceiveGoodsRequest": every quantity is greater
/// than zero and the notes have at most 2000 characters.
/// </summary>
public sealed class ReceiveGoodsCommandValidator : AbstractValidator<ReceiveGoodsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveGoodsCommandValidator"/> class.
    /// </summary>
    public ReceiveGoodsCommandValidator()
    {
        _ = RuleFor(c => c.Lines).Custom(ValidateLines);
        _ = RuleFor(c => c.Notes)
            .MaximumLength(GoodsReceipt.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.");
    }

    private static void ValidateLines(IReadOnlyDictionary<string, decimal>? lines, ValidationContext<ReceiveGoodsCommand> context)
    {
        if (lines is null)
        {
            return;
        }

        foreach (var (key, quantity) in lines)
        {
            if (quantity <= 0)
            {
                context.AddFailure("lines." + key, $"The lines.{key} field must be greater than 0.");
            }
        }
    }
}

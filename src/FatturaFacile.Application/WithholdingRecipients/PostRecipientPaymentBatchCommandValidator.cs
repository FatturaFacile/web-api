// <copyright file="PostRecipientPaymentBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="PostRecipientPaymentBatchCommand"/>.</summary>
public sealed class PostRecipientPaymentBatchCommandValidator : AbstractValidator<PostRecipientPaymentBatchCommand>
{
    /// <summary>The highest number of payments of a batch.</summary>
    public const int MaxItems = 200;

    /// <summary>Initializes a new instance of the <see cref="PostRecipientPaymentBatchCommandValidator"/> class.</summary>
    public PostRecipientPaymentBatchCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(PostRecipientPaymentBatchCommand command, ValidationContext<PostRecipientPaymentBatchCommand> context)
    {
        if (command.Items is not { Count: > 0 and <= MaxItems } items)
        {
            context.AddFailure("items", "The items field must have between 1 and 200 items.");
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            RecipientPaymentRules.Check(context, string.Create(CultureInfo.InvariantCulture, $"items.{index}."), items[index]);
        }
    }
}

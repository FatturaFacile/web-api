// <copyright file="BatchSendSelfInvoicesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of <see cref="BatchSendSelfInvoicesCommand"/> (Laravel "BatchSendSelfInvoiceRequest").</summary>
public sealed class BatchSendSelfInvoicesCommandValidator : AbstractValidator<BatchSendSelfInvoicesCommand>
{
    /// <summary>The most self-invoices a batch can send.</summary>
    public const int MaxIds = 50;

    private const string Field = "ids";

    /// <summary>Initializes a new instance of the <see cref="BatchSendSelfInvoicesCommandValidator"/> class.</summary>
    public BatchSendSelfInvoicesCommandValidator()
    {
        _ = RuleFor(c => c.Ids)
            .Must(ids => ids is { Count: > 0 })
            .WithMessage("The ids field is required.")
            .OverridePropertyName(Field);
        _ = RuleFor(c => c.Ids)
            .Must(ids => ids!.Count <= MaxIds)
            .When(c => c.Ids is not null)
            .WithMessage($"The ids field must not have more than {MaxIds} items.")
            .OverridePropertyName(Field);
        _ = RuleFor(c => c.Ids).Custom(CheckItems).When(c => c.Ids is { Count: > 0 and <= MaxIds });
    }

    private static void CheckItems(IReadOnlyList<string>? ids, ValidationContext<BatchSendSelfInvoicesCommand> context)
    {
        for (var index = 0; index < ids!.Count; index++)
        {
            if (!Guid.TryParseExact(ids[index], "D", out _))
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"{Field}.{index}");
                context.AddFailure(field, $"The {field} field must be a valid UUID.");
            }
        }
    }
}

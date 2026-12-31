// <copyright file="SimulateAdrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates a simulation.</summary>
public sealed class SimulateAdrCommandValidator : AbstractValidator<SimulateAdrCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateAdrCommandValidator"/> class.</summary>
    public SimulateAdrCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static bool IsValid(AdrLoadRow row) => HasValidQuantity(row) && HasValidTexts(row);

    private static bool HasValidQuantity(AdrLoadRow row) => row.ProductId != Guid.Empty && row.Quantity is >= 0m and <= 100_000_000m;

    private static bool HasValidTexts(AdrLoadRow row) => (row.Unit?.Length ?? 0) <= 10 && (row.Description?.Length ?? 0) <= 255;

    private static void Validate(SimulateAdrCommand c, ValidationContext<SimulateAdrCommand> context)
    {
        if (c.Items.Count is 0 or > 500)
        {
            context.AddFailure("items", "The items field must have between 1 and 500 items.");
        }

        if (!c.Items.All(IsValid))
        {
            context.AddFailure("items", "The items field is invalid.");
        }

        if (c.Language is { } language && !AdrValues.Languages.Contains(language, StringComparer.Ordinal))
        {
            context.AddFailure("language", "The selected language is invalid.");
        }
    }
}

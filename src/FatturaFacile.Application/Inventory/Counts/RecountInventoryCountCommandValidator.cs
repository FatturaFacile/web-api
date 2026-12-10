// <copyright file="RecountInventoryCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="RecountInventoryCountCommand"/>.
/// </summary>
public sealed class RecountInventoryCountCommandValidator : AbstractValidator<RecountInventoryCountCommand>
{
    private const int MaxLines = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecountInventoryCountCommandValidator"/> class.
    /// </summary>
    public RecountInventoryCountCommandValidator()
    {
        _ = RuleFor(c => c.LineIds.Value)
            .Must(ids => ids is { Count: > 0 })
            .WithMessage("The line ids field is required.")
            .OverridePropertyName("line_ids");
        _ = RuleFor(c => c.LineIds.Value)
            .Must(ids => ids is null || ids.Count <= MaxLines)
            .WithMessage($"The line ids field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("line_ids");
        _ = RuleFor(c => c.LineIds.Value).Custom(ValidateIds);
    }

    private static void ValidateIds(IReadOnlyList<string>? ids, ValidationContext<RecountInventoryCountCommand> context)
    {
        var seen = new HashSet<Guid>();
        for (var index = 0; ids is not null && index < ids.Count; index++)
        {
            var key = "line_ids." + index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParseExact(ids[index], "D", out var id))
            {
                context.AddFailure(key, $"The {InventoryRules.Label(key)} field must be a valid UUID.");
            }
            else if (!seen.Add(id))
            {
                context.AddFailure(key, $"The {InventoryRules.Label(key)} field has a duplicate value.");
            }
        }
    }
}

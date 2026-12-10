// <copyright file="GenerateProductVariantsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Validates <see cref="GenerateProductVariantsCommand"/>: a matrix of one to five attributes with distinct, valid values that
/// generates at most 250 variants, and a price modifier that does not give a negative price.
/// </summary>
public sealed class GenerateProductVariantsCommandValidator : AbstractValidator<GenerateProductVariantsCommand>
{
    private const decimal ModifierLimit = 1_000_000m;
    private const decimal MinimumPercent = -100m;

    private static readonly string[] BarcodeTypeNames = ["ean13", "code128"];

    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateProductVariantsCommandValidator"/> class.
    /// </summary>
    public GenerateProductVariantsCommandValidator()
    {
        _ = RuleFor(c => c).Custom(ValidateMatrix);

        _ = When(c => c.PriceModifier.Value is not null, () =>
        {
            _ = RuleFor(c => c.PriceModifier.Value!.Type)
                .Must(type => string.Equals(type, PriceModifier.FixedType, StringComparison.Ordinal) || string.Equals(type, PriceModifier.PercentType, StringComparison.Ordinal))
                .WithMessage("The selected price modifier type is invalid.")
                .OverridePropertyName("price_modifier.type");
            _ = RuleFor(c => c.PriceModifier.Value!.Value)
                .NotNull()
                .WithMessage("The price modifier value field is required.")
                .Must(value => value is null or (>= -ModifierLimit and <= ModifierLimit))
                .WithMessage("The price modifier value field must be between -1000000 and 1000000.")
                .OverridePropertyName("price_modifier.value");
        });

        foreach (var (name, selector) in Flags())
        {
            _ = When(c => selector(c).HasValue, () =>
                RuleFor(c => selector(c).Value)
                    .NotNull()
                    .WithMessage("The " + name.Replace('_', ' ') + " field must be true or false.")
                    .OverridePropertyName(name));
        }

        _ = When(c => c.BarcodeType.HasValue, () =>
            RuleFor(c => c.BarcodeType.Value)
                .Must(type => BarcodeTypeNames.Contains(type, StringComparer.Ordinal))
                .WithMessage("The selected barcode type is invalid.")
                .OverridePropertyName("barcode_type"));

        _ = When(c => c.MinStock.Value is not null, () =>
            RuleFor(c => c.MinStock.Value)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The min stock field must be at least 0.")
                .OverridePropertyName("min_stock"));
    }

    private static IEnumerable<(string Name, Func<GenerateProductVariantsCommand, Optional<bool?>> Selector)> Flags()
    {
        yield return ("auto_generate_sku", c => c.AutoGenerateSku);
        yield return ("generate_barcode", c => c.GenerateBarcode);
        yield return (VariantAttributes.DiscontinueFlag, c => c.DiscontinueOnZeroStock);
    }

    private static void ValidateMatrix(GenerateProductVariantsCommand command, ValidationContext<GenerateProductVariantsCommand> context)
    {
        if (command.Attributes.Value is not { Count: > 0 } matrix)
        {
            context.AddFailure("attributes", "The attributes field is required.");
            return;
        }

        if (matrix.Count > VariantAttributes.MaxOptions)
        {
            context.AddFailure("attributes", string.Create(CultureInfo.InvariantCulture, $"The attributes field must not have more than {VariantAttributes.MaxOptions} items."));
            return;
        }

        var shapeErrors = false;
        foreach (var (name, values) in matrix)
        {
            if (values.ValueKind != JsonValueKind.Array)
            {
                context.AddFailure("attributes." + name, "The attributes." + name + " field must be an array.");
                shapeErrors = true;
            }
            else if (values.GetArrayLength() == 0)
            {
                context.AddFailure("attributes." + name, "The attributes." + name + " field must have at least 1 items.");
                shapeErrors = true;
            }
        }

        if (shapeErrors)
        {
            return;
        }

        ValidateCombinations(command, matrix, context);
    }

    private static void ValidateCombinations(GenerateProductVariantsCommand command, IReadOnlyDictionary<string, JsonElement> matrix, ValidationContext<GenerateProductVariantsCommand> context)
    {
        long count = 1;
        foreach (var (name, values) in matrix)
        {
            if (!VariantAttributes.IsValidName(name) || string.Equals(name, VariantAttributes.DiscontinueFlag, StringComparison.Ordinal))
            {
                context.AddFailure("attributes", VariantMessages.AttributeNameInvalid);
                return;
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var elements = values.EnumerateArray();
            foreach (var value in elements)
            {
                if (!VariantAttributes.IsValidValue(value))
                {
                    context.AddFailure("attributes." + name, VariantMessages.AttributeValueInvalid(name));
                    return;
                }

                if (!seen.Add(VariantAttributes.ScalarText(value)!.Trim()))
                {
                    context.AddFailure("attributes." + name, VariantMessages.AttributeValuesDuplicated(name));
                    return;
                }
            }

            count *= seen.Count;
        }

        if (count > ProductVariantFactory.MaxCombinations)
        {
            context.AddFailure("attributes", VariantMessages.TooManyCombinations((int)Math.Min(count, int.MaxValue), ProductVariantFactory.MaxCombinations));
        }

        if (command.PriceModifier.Value is { Value: < MinimumPercent } modifier && string.Equals(modifier.Type, PriceModifier.PercentType, StringComparison.Ordinal))
        {
            context.AddFailure("price_modifier.value", VariantMessages.PriceModifierInvalid);
        }
    }
}

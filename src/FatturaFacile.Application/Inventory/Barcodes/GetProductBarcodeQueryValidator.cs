// <copyright file="GetProductBarcodeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// Validates <see cref="GetProductBarcodeQuery"/>: a known format and type, a scale from 1 to 10 and a height from 10 to 300.
/// </summary>
public sealed class GetProductBarcodeQueryValidator : AbstractValidator<GetProductBarcodeQuery>
{
    private const int MinScale = 1;
    private const int MaxScale = 10;
    private const int MinHeight = 10;
    private const int MaxHeight = 300;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetProductBarcodeQueryValidator"/> class.
    /// </summary>
    public GetProductBarcodeQueryValidator()
    {
        _ = When(q => !string.IsNullOrEmpty(q.Format), () =>
            RuleFor(q => q.Format)
                .Must(format => BarcodeFormats.All.Contains(format!, StringComparer.Ordinal))
                .WithMessage("The selected format is invalid.")
                .OverridePropertyName("format"));

        _ = When(q => !string.IsNullOrEmpty(q.Type), () =>
            RuleFor(q => q.Type)
                .Must(type => BarcodeTypes.All.Contains(type!, StringComparer.Ordinal))
                .WithMessage("The selected type is invalid.")
                .OverridePropertyName("type"));

        _ = When(q => !string.IsNullOrEmpty(q.Scale), () =>
            RuleFor(q => q.Scale)
                .Must(scale => IsWithin(scale!, MinScale, MaxScale))
                .WithMessage($"The scale field must be an integer between {MinScale} and {MaxScale}.")
                .OverridePropertyName("scale"));

        _ = When(q => !string.IsNullOrEmpty(q.Height), () =>
            RuleFor(q => q.Height)
                .Must(height => IsWithin(height!, MinHeight, MaxHeight))
                .WithMessage($"The height field must be an integer between {MinHeight} and {MaxHeight}.")
                .OverridePropertyName("height"));
    }

    private static bool IsWithin(string value, int minimum, int maximum) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number >= minimum && number <= maximum;
}

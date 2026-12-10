// <copyright file="PrintLabelsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Validates <see cref="PrintLabelsCommand"/>: the layout mode and geometry, one to 200 lines of existing products with 1 to 500
/// labels each, the content options, and finally that the resolved sheet fits the page and the request is not too large.
/// </summary>
public sealed class PrintLabelsCommandValidator : AbstractValidator<PrintLabelsCommand>
{
    private const decimal MinFontSize = 4m;
    private const decimal MaxFontSize = 48m;

    private static readonly string[] LabelBarcodeTypes = ["ean13", "code128", "qrcode"];

    private static readonly (string Name, Func<LabelLayoutInput, decimal?> Read, decimal Min, decimal Max)[] Measures =
    [
        ("page_width_mm", l => l.PageWidthMm, 10m, 1000m),
        ("page_height_mm", l => l.PageHeightMm, 10m, 1500m),
        ("margin_top_mm", l => l.MarginTopMm, 0m, 100m),
        ("margin_right_mm", l => l.MarginRightMm, 0m, 100m),
        ("margin_bottom_mm", l => l.MarginBottomMm, 0m, 100m),
        ("margin_left_mm", l => l.MarginLeftMm, 0m, 100m),
        ("rows", l => l.Rows, 1m, 100m),
        ("cols", l => l.Cols, 1m, 50m),
        ("label_width_mm", l => l.LabelWidthMm, 5m, 500m),
        ("label_height_mm", l => l.LabelHeightMm, 5m, 500m),
        ("gap_x_mm", l => l.GapXMm, 0m, 50m),
        ("gap_y_mm", l => l.GapYMm, 0m, 50m),
    ];

    private readonly IRepository<CatalogProduct> _products;
    private readonly LabelLayoutResolver _resolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="PrintLabelsCommandValidator"/> class.
    /// </summary>
    /// <param name="products">The product repository.</param>
    /// <param name="resolver">The layout resolver.</param>
    public PrintLabelsCommandValidator(IRepository<CatalogProduct> products, LabelLayoutResolver resolver)
    {
        _products = products;
        _resolver = resolver;

        _ = When(c => c.LayoutMode.Value is not null, () =>
            RuleFor(c => c.LayoutMode.Value)
                .Must(mode => string.Equals(mode, PrintLabelsCommand.PresetMode, StringComparison.Ordinal) || string.Equals(mode, PrintLabelsCommand.CustomMode, StringComparison.Ordinal))
                .WithMessage("The selected layout mode is invalid.")
                .OverridePropertyName("layout_mode"));

        _ = When(c => c.Preset.Value is not null, () =>
            RuleFor(c => c.Preset.Value)
                .MaximumLength(50)
                .OverridePropertyName("preset"));

        _ = When(c => c.StartOffset.HasValue, () =>
            RuleFor(c => c.StartOffset.Value)
                .NotNull()
                .WithMessage("The start offset field must be an integer.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("The start offset field must be at least 0.")
                .OverridePropertyName("start_offset"));

        _ = When(c => c.ContentOptions.Value is not null, () =>
        {
            _ = RuleFor(c => c.ContentOptions.Value!.BarcodeType)
                .Must(type => type is null || LabelBarcodeTypes.Contains(type, StringComparer.Ordinal))
                .WithMessage("The selected content options barcode type is invalid.")
                .OverridePropertyName("content_options.barcode_type");
            _ = RuleFor(c => c.ContentOptions.Value!.FontSizePt)
                .Must(size => size is null or (>= MinFontSize and <= MaxFontSize))
                .WithMessage("The content options font size pt field must be between 4 and 48.")
                .OverridePropertyName("content_options.font_size_pt");
        });

        _ = RuleFor(c => c).Custom(ValidateLayout);
        _ = RuleFor(c => c).CustomAsync(ValidateItemsAsync);
    }

    /// <summary>
    /// Validates the payload and, when it is structurally valid, the sheet geometry it resolves to.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="cancellation">The cancellation token.</param>
    /// <returns>The validation result.</returns>
    public override Task<ValidationResult> ValidateAsync(ValidationContext<PrintLabelsCommand> context, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        return ValidateWithLayoutAsync(context, cancellation);
    }

    private static void ValidateLayout(PrintLabelsCommand command, ValidationContext<PrintLabelsCommand> context)
    {
        var custom = string.Equals(command.LayoutMode.Value, PrintLabelsCommand.CustomMode, StringComparison.Ordinal);
        if (command.Layout.Value is not { } layout)
        {
            if (custom)
            {
                context.AddFailure("layout", "The layout field is required when layout mode is custom.");
            }

            return;
        }

        foreach (var (name, read, min, max) in Measures)
        {
            var value = read(layout);
            if (value is null)
            {
                if (custom)
                {
                    context.AddFailure("layout." + name, "The layout " + name.Replace('_', ' ') + " field is required when layout mode is custom.");
                }
            }
            else if (value < min || value > max)
            {
                context.AddFailure("layout." + name, string.Create(CultureInfo.InvariantCulture, $"The layout {name.Replace('_', ' ')} field must be between {min} and {max}."));
            }
        }
    }

    private async Task ValidateItemsAsync(PrintLabelsCommand command, ValidationContext<PrintLabelsCommand> context, CancellationToken cancellationToken)
    {
        if (command.Items.Value is not { Count: > 0 } items)
        {
            context.AddFailure("items", "The items field is required.");
            return;
        }

        if (items.Count > LabelPresetCatalog.MaxItems)
        {
            context.AddFailure("items", string.Create(CultureInfo.InvariantCulture, $"The items field must not have more than {LabelPresetCatalog.MaxItems} items."));
            return;
        }

        var ids = items.Where(i => i.ProductId is not null).Select(i => i.ProductId!.Value).Distinct().ToArray();
        var known = (await _products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToHashSet();
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"items.{index}");
            if (item.ProductId is not { } productId)
            {
                context.AddFailure(prefix + ".product_id", $"The {prefix}.product_id field is required.");
            }
            else if (!known.Contains(productId))
            {
                context.AddFailure(prefix + ".product_id", $"The selected {prefix}.product_id is invalid.");
            }

            if (item.Quantity is not { } quantity)
            {
                context.AddFailure(prefix + ".quantity", $"The {prefix}.quantity field is required.");
            }
            else if (quantity is < 1 or > LabelPresetCatalog.MaxQuantityPerItem)
            {
                context.AddFailure(prefix + ".quantity", string.Create(CultureInfo.InvariantCulture, $"The {prefix}.quantity field must be between 1 and {LabelPresetCatalog.MaxQuantityPerItem}."));
            }
        }
    }

    private async Task<ValidationResult> ValidateWithLayoutAsync(ValidationContext<PrintLabelsCommand> context, CancellationToken cancellation)
    {
        var result = await base.ValidateAsync(context, cancellation).ConfigureAwait(false);
        if (!result.IsValid)
        {
            return result;
        }

        var resolution = await _resolver.ResolveAsync(context.InstanceToValidate, cancellation).ConfigureAwait(false);
        foreach (var (field, message) in resolution.Failures)
        {
            result.Errors.Add(new ValidationFailure(field, message));
        }

        return result;
    }
}

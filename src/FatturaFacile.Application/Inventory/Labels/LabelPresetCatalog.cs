// <copyright file="LabelPresetCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// The factory presets and limits of the label printing (Laravel "config/labels.php"). All measures are in millimetres.
/// </summary>
public static class LabelPresetCatalog
{
    /// <summary>
    /// The maximum number of copies of one product label.
    /// </summary>
    public const int MaxQuantityPerItem = 500;

    /// <summary>
    /// The maximum number of labels of one request.
    /// </summary>
    public const int MaxLabelsPerRequest = 2000;

    /// <summary>
    /// The maximum number of distinct items of one request.
    /// </summary>
    public const int MaxItems = 200;

    /// <summary>
    /// Gets the factory presets, in display order.
    /// </summary>
    public static IReadOnlyList<LabelPreset> SystemPresets { get; } =
    [
        new LabelPreset(
            "a4_3x8_65x33",
            "A4 sheet, 3 x 8 labels (65 x 33.8 mm)",
            IsSystem: true,
            new LabelSheetConfig(210m, 297m, 13.3m, 7.5m, 13.3m, 7.5m, 8, 3, 65m, 33.8m),
            new LabelContentOptionsInput(FontSizePt: 8m)),
        new LabelPreset(
            "a4_2x7_105x42",
            "A4 sheet, 2 x 7 labels (105 x 42.4 mm)",
            IsSystem: true,
            new LabelSheetConfig(210m, 297m, 0.1m, 0m, 0.1m, 0m, 7, 2, 105m, 42.4m),
            new LabelContentOptionsInput(FontSizePt: 10m)),
        new LabelPreset(
            "thermal_50x30",
            "Thermal roll label 50 x 30 mm",
            IsSystem: true,
            new LabelSheetConfig(50m, 30m, 0m, 0m, 0m, 0m, 1, 1, 50m, 30m),
            new LabelContentOptionsInput(FontSizePt: 7m)),
        new LabelPreset(
            "thermal_60x40",
            "Thermal roll label 60 x 40 mm",
            IsSystem: true,
            new LabelSheetConfig(60m, 40m, 0m, 0m, 0m, 0m, 1, 1, 60m, 40m),
            new LabelContentOptionsInput(FontSizePt: 8m)),
    ];
}

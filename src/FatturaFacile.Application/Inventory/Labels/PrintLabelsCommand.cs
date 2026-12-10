// <copyright file="PrintLabelsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Prints a sheet of product labels as a PDF. Nothing is stored, so it is a command only because it carries a body.
/// </summary>
public sealed record PrintLabelsCommand : ICommand<LabelPdfFile>
{
    /// <summary>
    /// The layout mode that uses a preset.
    /// </summary>
    public const string PresetMode = "preset";

    /// <summary>
    /// The layout mode that uses an explicit geometry.
    /// </summary>
    public const string CustomMode = "custom";

    /// <summary>
    /// Gets the layout mode, "preset" (the default) or "custom".
    /// </summary>
    public Optional<string?> LayoutMode { get; init; }

    /// <summary>
    /// Gets the preset key (system presets first, then the custom presets of the tenant); the default preset of the tenant when
    /// absent.
    /// </summary>
    public Optional<string?> Preset { get; init; }

    /// <summary>
    /// Gets the explicit geometry, required in "custom" mode.
    /// </summary>
    public Optional<LabelLayoutInput?> Layout { get; init; }

    /// <summary>
    /// Gets the number of cells to skip on the first page, to continue a partly used sheet.
    /// </summary>
    public Optional<int?> StartOffset { get; init; }

    /// <summary>
    /// Gets the products to print (1 to 200 lines).
    /// </summary>
    public Optional<IReadOnlyList<LabelItemInput>?> Items { get; init; }

    /// <summary>
    /// Gets the content options of the labels.
    /// </summary>
    public Optional<LabelContentOptionsInput?> ContentOptions { get; init; }

    /// <summary>
    /// Gets a value indicating whether the PDF is displayed in the browser instead of downloaded.
    /// </summary>
    public bool Inline { get; init; }
}

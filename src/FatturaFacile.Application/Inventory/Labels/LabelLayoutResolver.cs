// <copyright file="LabelLayoutResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Resolves the sheet geometry of a print request once its payload is structurally valid: a preset key (system presets first,
/// then the tenant presets, falling back to the default preset of the tenant) or an explicit custom layout.
/// </summary>
/// <param name="registry">The preset registry.</param>
public sealed class LabelLayoutResolver(LabelPresetRegistry registry)
{
    private static readonly LabelLayoutInput EmptyLayout = new(PageWidthMm: null, PageHeightMm: null, MarginTopMm: null, MarginRightMm: null, MarginBottomMm: null, MarginLeftMm: null, Rows: null, Cols: null, LabelWidthMm: null, LabelHeightMm: null, GapXMm: null, GapYMm: null);

    /// <summary>
    /// Resolves the geometry of a request.
    /// </summary>
    /// <param name="command">The print request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolution, with its failures when the request cannot be printed.</returns>
    public Task<LabelLayoutResolution> ResolveAsync(PrintLabelsCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return ResolveCoreAsync(command, cancellationToken);
    }

    private async Task<LabelLayoutResolution> ResolveCoreAsync(PrintLabelsCommand command, CancellationToken cancellationToken)
    {
        var failures = new List<KeyValuePair<string, string>>();
        var offset = command.StartOffset.Value ?? 0;
        LabelSheetConfig config;
        LabelContentOptionsInput? defaults = null;
        string errorKey;

        if (string.Equals(command.LayoutMode.Value, PrintLabelsCommand.CustomMode, StringComparison.Ordinal))
        {
            config = (command.Layout.Value ?? EmptyLayout).ToConfig(offset);
            errorKey = "layout";
        }
        else
        {
            errorKey = "preset";
            var key = command.Preset.Value is { Length: > 0 } requested
                ? requested
                : await registry.DefaultKeyAsync(cancellationToken).ConfigureAwait(false) ?? string.Empty;
            if (key.Length == 0)
            {
                failures.Add(new("preset", "Choose a label preset or set a default preset in the label preferences."));
                return new LabelLayoutResolution(Config: null, PresetDefaults: null, failures);
            }

            var preset = await registry.FindAsync(key, cancellationToken).ConfigureAwait(false);
            if (preset is null)
            {
                failures.Add(new("preset", $"The label preset \"{key}\" does not exist."));
                return new LabelLayoutResolution(Config: null, PresetDefaults: null, failures);
            }

            config = preset.Geometry with { StartOffset = offset };
            defaults = preset.Defaults;
        }

        if (!config.Fits())
        {
            failures.Add(new(errorKey, "The label grid does not fit on the page: check page size, margins, spacing and label size."));
        }

        if (offset >= config.LabelsPerPage)
        {
            failures.Add(new("start_offset", string.Create(CultureInfo.InvariantCulture, $"The start offset must be lower than the number of labels per page ({config.LabelsPerPage}).")));
        }

        var total = (command.Items.Value ?? []).Sum(item => item.Quantity ?? 0);
        if (total > LabelPresetCatalog.MaxLabelsPerRequest)
        {
            failures.Add(new("items", string.Create(CultureInfo.InvariantCulture, $"A single request can print at most {LabelPresetCatalog.MaxLabelsPerRequest} labels.")));
        }

        return new LabelLayoutResolution(config, defaults, failures);
    }
}

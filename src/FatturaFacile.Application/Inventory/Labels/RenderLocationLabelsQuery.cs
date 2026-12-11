// <copyright file="RenderLocationLabelsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Prints the location labels of bins (the legacy "LocationTopologyController@labels"): ZPL for a label printer; the PDF sheet
/// is not available yet.
/// </summary>
public sealed record RenderLocationLabelsQuery : IQuery<LocationLabelFile>
{
    /// <summary>
    /// Gets the bins to print (required, 1 to 500 identifiers).
    /// </summary>
    public Optional<IReadOnlyList<string>?> BinIds { get; init; }

    /// <summary>
    /// Gets the output format: "zpl" or "pdf" (required).
    /// </summary>
    public Optional<string?> Format { get; init; }

    /// <summary>
    /// Gets the label size in millimetres: "100x50" (the default) or "50x25".
    /// </summary>
    public Optional<string?> Size { get; init; }
}

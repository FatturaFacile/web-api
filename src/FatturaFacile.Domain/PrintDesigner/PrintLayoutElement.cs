// <copyright file="PrintLayoutElement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>An element of a layout with its position on the page (container children are positioned relative to their container).</summary>
/// <param name="Raw">The element as the designer sent it.</param>
/// <param name="AbsoluteX">The left edge on the page.</param>
/// <param name="AbsoluteY">The top edge on the page.</param>
/// <param name="ParentId">The identifier of the container, if any.</param>
public sealed record PrintLayoutElement(JsonElement Raw, double AbsoluteX, double AbsoluteY, string? ParentId)
{
    /// <summary>Gets the identifier, empty when missing.</summary>
    public string Id => PrintLayoutJson.GetString(Raw, "id") ?? string.Empty;

    /// <summary>Gets the type, empty when missing.</summary>
    public string Type => PrintLayoutJson.GetText(Raw, "type");

    /// <summary>Gets the width, zero when missing.</summary>
    public double Width => PrintLayoutJson.GetNumber(Raw, "width") ?? 0d;

    /// <summary>Gets the height, zero when missing.</summary>
    public double Height => PrintLayoutJson.GetNumber(Raw, "height") ?? 0d;
}

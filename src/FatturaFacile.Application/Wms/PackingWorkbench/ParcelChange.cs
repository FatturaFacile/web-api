// <copyright file="ParcelChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The change of an open parcel: the packaging, the dimensions and the content; a field that was not sent stays as it is.
/// </summary>
public sealed record ParcelChange
{
    /// <summary>Gets the carton type; null removes the packaging.</summary>
    public Optional<string?> PackagingTypeCode { get; init; }

    /// <summary>Gets the length in centimeters.</summary>
    public Optional<decimal?> LengthCm { get; init; }

    /// <summary>Gets the width in centimeters.</summary>
    public Optional<decimal?> WidthCm { get; init; }

    /// <summary>Gets the height in centimeters.</summary>
    public Optional<decimal?> HeightCm { get; init; }

    /// <summary>Gets the content; replaces the content of the parcel.</summary>
    public Optional<IReadOnlyList<ParcelItemInput>?> Items { get; init; }
}

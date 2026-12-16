// <copyright file="GetAssetTagsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Reads the tag data of up to 200 assets, for batch label printing (Laravel "AssetTagsRequest").</summary>
public sealed record GetAssetTagsQuery : IQuery<IReadOnlyList<AssetTagDto>>
{
    /// <summary>Gets the identifiers of the assets, sent as text so that a wrong value is reported with the validation errors.</summary>
    public Optional<IReadOnlyList<string>?> AssetIds { get; init; }
}

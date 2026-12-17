// <copyright file="MesSyncManifestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>A page of the revisions of a resource, to repair a replica.</summary>
/// <param name="SchemaVersion">The schema version.</param>
/// <param name="Resource">The resource.</param>
/// <param name="Items">The revisions.</param>
/// <param name="NextCursor">The cursor of the next page.</param>
/// <param name="HasMore">Whether more entities wait.</param>
/// <param name="Watermark">The highest sequence.</param>
public sealed record MesSyncManifestDto(int SchemaVersion, string Resource, IReadOnlyList<MesSyncRevisionDto> Items, string? NextCursor, bool HasMore, long Watermark);

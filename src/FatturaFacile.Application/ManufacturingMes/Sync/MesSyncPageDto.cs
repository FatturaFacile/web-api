// <copyright file="MesSyncPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>A page of changes, in the wire format of the MES Core.</summary>
/// <param name="SchemaVersion">The schema version.</param>
/// <param name="Resource">The resource.</param>
/// <param name="Data">The changes.</param>
/// <param name="NextSeq">The cursor of the next pull.</param>
/// <param name="HasMore">Whether more changes wait.</param>
/// <param name="Watermark">The highest sequence.</param>
public sealed record MesSyncPageDto(int SchemaVersion, string Resource, IReadOnlyList<MesSyncItemDto> Data, long NextSeq, bool HasMore, long Watermark);

// <copyright file="BatchResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>What was queued.</summary>
/// <param name="Enrich">Whether partners are enriched from the registries.</param>
/// <param name="ScanDuplicates">Whether duplicates are scanned.</param>
public sealed record BatchResultDto(bool Enrich, bool ScanDuplicates);

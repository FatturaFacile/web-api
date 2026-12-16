// <copyright file="RateSyncResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>The runs a manual synchronisation opened.</summary>
/// <param name="Runs">The runs, one per provider.</param>
public sealed record RateSyncResultDto(IReadOnlyList<ExchangeRateSyncRunDto> Runs);

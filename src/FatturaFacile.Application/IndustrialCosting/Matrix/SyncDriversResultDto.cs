// <copyright file="SyncDriversResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>The outcome of a driver sync.</summary>
/// <param name="SyncedPools">The number of updated activity pools.</param>
public sealed record SyncDriversResultDto(int SyncedPools);

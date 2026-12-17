// <copyright file="MesSyncSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>The current state of one published entity.</summary>
/// <param name="EntityId">The entity.</param>
/// <param name="Payload">The JSON payload.</param>
/// <param name="EffectiveFrom">The start of a dated entity.</param>
public sealed record MesSyncSource(Guid EntityId, string Payload, DateTime? EffectiveFrom = null);

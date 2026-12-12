// <copyright file="LotState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The state of a lot as stored.
/// </summary>
/// <param name="Status">The compliance status.</param>
/// <param name="Quarantined">Whether the lot is quarantined.</param>
/// <param name="Location">The quarantine bin.</param>
public sealed record LotState(string? Status, bool Quarantined, Guid? Location);

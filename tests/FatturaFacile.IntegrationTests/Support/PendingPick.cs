// <copyright file="PendingPick.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A seeded pick list with its pending stop.
/// </summary>
/// <param name="List">The pick list.</param>
/// <param name="Line">The pick stop.</param>
public sealed record PendingPick(Guid List, Guid Line);

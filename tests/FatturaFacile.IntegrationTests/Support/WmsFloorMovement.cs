// <copyright file="WmsFloorMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A stock movement to seed.
/// </summary>
/// <param name="Item">The stock item.</param>
/// <param name="Source">The bin the stock left.</param>
/// <param name="Destination">The bin the stock entered, if any.</param>
/// <param name="Type">The movement type.</param>
/// <param name="At">When the movement was executed.</param>
public sealed record WmsFloorMovement(Guid Item, Guid? Source, Guid? Destination, string Type, DateTime At);

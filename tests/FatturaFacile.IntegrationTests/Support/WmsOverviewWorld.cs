// <copyright file="WmsOverviewWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The records of the WMS dashboard, overview and map tests.
/// </summary>
/// <param name="Warehouse">The warehouse with the structure.</param>
/// <param name="Destination">The second warehouse.</param>
/// <param name="Zone">The zone of the structure.</param>
/// <param name="ItemA">The first item (reorder rule at critical level).</param>
/// <param name="ItemB">The second item (reorder rule at low level).</param>
/// <param name="Door">The dock door code of the warehouse.</param>
public sealed record WmsOverviewWorld(Guid Warehouse, Guid Destination, Guid Zone, Guid ItemA, Guid ItemB, string Door);

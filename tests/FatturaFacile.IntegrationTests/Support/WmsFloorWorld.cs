// <copyright file="WmsFloorWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The records of a company prepared to plan waves and analyse slotting: a warehouse with bins of every kind and three stock items of
/// different velocity.
/// </summary>
/// <param name="Warehouse">The warehouse.</param>
/// <param name="Zone">The only zone of the warehouse.</param>
/// <param name="Storage">The storage bin that holds the fast and the medium item.</param>
/// <param name="PickNear">A free picking bin, first on the pick path.</param>
/// <param name="PickFar">A free picking bin, second on the pick path.</param>
/// <param name="PickLocked">A free picking bin that is locked.</param>
/// <param name="PickHolding">A picking bin that holds the slow item.</param>
/// <param name="BulkNear">A free bulk bin, fifth on the pick path.</param>
/// <param name="BulkFar">A free bulk bin, ninth on the pick path.</param>
/// <param name="Fast">The item picked eight times (class A, 10 units in the storage bin).</param>
/// <param name="Medium">The item picked once (class B, 5 units in the storage bin).</param>
/// <param name="Slow">The item never picked (class C, 7 units in the picking bin).</param>
public sealed record WmsFloorWorld(
    Guid Warehouse,
    Guid Zone,
    Guid Storage,
    Guid PickNear,
    Guid PickFar,
    Guid PickLocked,
    Guid PickHolding,
    Guid BulkNear,
    Guid BulkFar,
    Guid Fast,
    Guid Medium,
    Guid Slow);

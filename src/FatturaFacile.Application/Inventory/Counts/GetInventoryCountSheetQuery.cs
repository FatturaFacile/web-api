// <copyright file="GetInventoryCountSheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Gets the count sheet of a session: the lines to count, blind while the session is blind.
/// </summary>
/// <param name="Id">The session.</param>
/// <param name="PendingOnly">Whether only the lines still to count (including recounts) are returned.</param>
public sealed record GetInventoryCountSheetQuery(Guid Id, bool PendingOnly) : IQuery<InventoryCountSheetDto>;

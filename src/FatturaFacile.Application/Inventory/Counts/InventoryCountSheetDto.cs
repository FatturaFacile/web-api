// <copyright file="InventoryCountSheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The count sheet of a session: the session and the lines to count. A blind sheet never carries the system quantity, the unit cost or
/// the variance.
/// </summary>
/// <param name="Session">The session, without its lines.</param>
/// <param name="Lines">The lines.</param>
public sealed record InventoryCountSheetDto(InventoryCountSessionDto Session, IReadOnlyList<IReadOnlyDictionary<string, object?>> Lines);

// <copyright file="LotRecallStockEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The stock of a lot in one bin.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="Row">The stock position.</param>
public sealed record LotRecallStockEntry(Guid LotId, LotRecallStockRowDto Row);

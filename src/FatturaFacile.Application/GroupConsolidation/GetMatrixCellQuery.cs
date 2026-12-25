// <copyright file="GetMatrixCellQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads what is behind one cell of the worksheet.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="AccountCode">The group account.</param>
/// <param name="Column">The column key.</param>
public sealed record GetMatrixCellQuery(Guid PerimeterId, string? AccountCode, string? Column) : IQuery<CellDetailDto>;

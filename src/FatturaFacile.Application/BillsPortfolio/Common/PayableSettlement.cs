// <copyright file="PayableSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>The supplier open items an effect settles.</summary>
/// <param name="SupplierId">The supplier the items belong to.</param>
/// <param name="Kind">The kind of allocation.</param>
/// <param name="Rows">The open items and amounts.</param>
/// <param name="Date">The day of the settlement.</param>
public sealed record PayableSettlement(Guid SupplierId, string Kind, IReadOnlyList<(Guid ItemId, decimal Amount)> Rows, DateOnly Date);

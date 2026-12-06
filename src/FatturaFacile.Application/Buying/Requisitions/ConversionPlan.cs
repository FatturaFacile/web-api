// <copyright file="ConversionPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The checked content of a conversion request.
/// </summary>
/// <param name="Prepared">The lines to convert, in request order.</param>
/// <param name="Requisitions">The requisitions the lines belong to.</param>
/// <param name="Lines">The requisition lines by identifier.</param>
/// <param name="QuantityByLine">The total quantity to convert per requisition line.</param>
/// <param name="Currency">The common currency of the requisitions.</param>
public sealed record ConversionPlan(
    IReadOnlyList<PreparedConversionLine> Prepared,
    IReadOnlyList<PurchaseRequisition> Requisitions,
    IReadOnlyDictionary<Guid, PurchaseRequisitionLine> Lines,
    IReadOnlyDictionary<Guid, decimal> QuantityByLine,
    string Currency);

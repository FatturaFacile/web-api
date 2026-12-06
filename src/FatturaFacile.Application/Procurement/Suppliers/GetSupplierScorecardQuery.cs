// <copyright file="GetSupplierScorecardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Computes and stores the quarterly scorecard of a supplier ("GET /procurement/suppliers/{id}/scorecard").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Year">The year as the client sent it (default: the current year).</param>
/// <param name="Quarter">The quarter as the client sent it (default: the current quarter).</param>
public sealed record GetSupplierScorecardQuery(Guid SupplierId, string? Year = null, string? Quarter = null) : IQuery<SupplierScorecardDto>
{
    /// <summary>
    /// The lowest year the scorecard accepts.
    /// </summary>
    public const int MinYear = 1;

    /// <summary>
    /// The highest year the scorecard accepts.
    /// </summary>
    public const int MaxYear = 9000;
}

// <copyright file="GetBidComparisonMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Reads the side-by-side bid comparison matrix of an RFQ.
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record GetBidComparisonMatrixQuery(Guid Id) : IQuery<IReadOnlyDictionary<string, object?>>;

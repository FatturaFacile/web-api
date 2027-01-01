// <copyright file="GetSupplierRfqComparisonQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The bids of a request side by side.</summary>
/// <param name="RfqId">The request.</param>
public sealed record GetSupplierRfqComparisonQuery(Guid RfqId) : IRequest<SupplierRfqComparisonDto>;

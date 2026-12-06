// <copyright file="GetLegacyComparisonQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Compares the supplier quotes of an RFQ by total and by line price (Laravel "RfqService::compare").
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record GetLegacyComparisonQuery(Guid Id) : IQuery<IReadOnlyDictionary<string, object?>>;

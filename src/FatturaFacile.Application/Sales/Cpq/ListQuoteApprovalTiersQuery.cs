// <copyright file="ListQuoteApprovalTiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Lists the approval ladder of the active tenant, by level.
/// </summary>
public sealed record ListQuoteApprovalTiersQuery : IQuery<IReadOnlyList<QuoteApprovalTierDto>>;

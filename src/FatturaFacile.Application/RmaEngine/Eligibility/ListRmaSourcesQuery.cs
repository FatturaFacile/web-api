// <copyright file="ListRmaSourcesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// Lists the original invoices and sales orders a return can refer to ("GET /api/v1/rma-engine/sources").
/// </summary>
/// <param name="CustomerId">The customer, when filtering.</param>
/// <param name="Type">The kind of source, when filtering: "invoice" or "sales_order".</param>
/// <param name="Search">A part of the document number.</param>
/// <param name="LegalEntityId">The legal entity whose policy applies.</param>
public sealed record ListRmaSourcesQuery(string? CustomerId, string? Type, string? Search, string? LegalEntityId) : IQuery<IReadOnlyList<RmaSourceDto>>;

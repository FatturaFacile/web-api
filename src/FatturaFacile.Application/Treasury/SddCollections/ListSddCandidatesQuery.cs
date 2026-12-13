// <copyright file="ListSddCandidatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Lists the receivables to collect by direct debit.</summary>
/// <param name="CollectionDate">The collection date.</param>
/// <param name="Scheme">CORE or B2B.</param>
/// <param name="CustomerId">The customer to keep.</param>
public sealed record ListSddCandidatesQuery(string? CollectionDate, string? Scheme, string? CustomerId) : IQuery<IReadOnlyList<SddCandidateDto>>;

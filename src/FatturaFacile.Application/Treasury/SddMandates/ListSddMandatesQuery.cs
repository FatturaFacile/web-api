// <copyright file="ListSddMandatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Lists the mandates, newest signature first.</summary>
/// <param name="Status">The status to keep.</param>
/// <param name="Scheme">The scheme to keep.</param>
/// <param name="CustomerId">The customer to keep.</param>
public sealed record ListSddMandatesQuery(string? Status, string? Scheme, string? CustomerId) : IQuery<IReadOnlyList<SddMandateDto>>;

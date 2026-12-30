// <copyright file="ListGovSodDocumentRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The segregation rule of every kind of document.</summary>
public sealed record ListGovSodDocumentRulesQuery
    : IRequest<IReadOnlyList<GovSodDocumentRuleDto>>;

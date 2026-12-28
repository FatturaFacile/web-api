// <copyright file="ListTaxRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Gets the active rules of the decision matrix in evaluation order.</summary>
public sealed record ListTaxRulesQuery : IRequest<IReadOnlyList<TaxRuleDto>>;

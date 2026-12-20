// <copyright file="ListSelfInvoiceRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Lists the global and the company classification rules: those of the company first, then by priority.</summary>
public sealed record ListSelfInvoiceRulesQuery : IQuery<IReadOnlyList<SelfInvoiceRuleDto>>;

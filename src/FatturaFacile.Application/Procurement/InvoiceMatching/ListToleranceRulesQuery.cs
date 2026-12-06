// <copyright file="ListToleranceRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Lists the tolerance rules, the narrowest scope first (Laravel "InvoiceMatchToleranceRuleController::index").
/// </summary>
public sealed record ListToleranceRulesQuery : IQuery<IReadOnlyList<InvoiceMatchToleranceRuleDto>>;

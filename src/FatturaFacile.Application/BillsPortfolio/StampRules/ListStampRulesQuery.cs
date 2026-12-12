// <copyright file="ListStampRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>Lists the global and company stamp duty rules.</summary>
public sealed record ListStampRulesQuery : IQuery<IReadOnlyList<StampRuleDto>>;

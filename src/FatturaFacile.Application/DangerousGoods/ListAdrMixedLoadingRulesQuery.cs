// <copyright file="ListAdrMixedLoadingRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the mixed loading rules.</summary>
public sealed record ListAdrMixedLoadingRulesQuery : IQuery<IReadOnlyList<AdrMixedLoadingRuleDto>>;

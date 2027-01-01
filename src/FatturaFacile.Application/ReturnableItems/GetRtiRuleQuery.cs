// <copyright file="GetRtiRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One demurrage rule.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetRtiRuleQuery(Guid Id) : IQuery<RtiRuleDto>;

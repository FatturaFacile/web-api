// <copyright file="GetDunningStrategyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Gets a dunning strategy with its steps.</summary>
/// <param name="Id">The strategy.</param>
public sealed record GetDunningStrategyQuery(Guid Id) : IQuery<DunningStrategyDto>;

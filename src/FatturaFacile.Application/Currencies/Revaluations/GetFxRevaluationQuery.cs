// <copyright file="GetFxRevaluationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Gets a revaluation with its lines.</summary>
/// <param name="Id">The revaluation.</param>
public sealed record GetFxRevaluationQuery(Guid Id) : IQuery<CurrencyFxRevaluationDto>;

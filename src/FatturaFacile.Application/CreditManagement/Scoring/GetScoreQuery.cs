// <copyright file="GetScoreQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Gets a score.</summary>
/// <param name="Id">The score.</param>
public sealed record GetScoreQuery(Guid Id) : IQuery<ScoreDto>;

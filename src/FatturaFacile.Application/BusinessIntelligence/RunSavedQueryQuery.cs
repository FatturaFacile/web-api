// <copyright file="RunSavedQueryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Runs a saved query.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RunSavedQueryQuery(Guid Id) : IQuery<BiQueryOutcomeDto>;

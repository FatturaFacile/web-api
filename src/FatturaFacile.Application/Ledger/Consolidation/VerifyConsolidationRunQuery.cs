// <copyright file="VerifyConsolidationRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Verifies a consolidation run against the inputs of its group as they are now (Laravel "ConsolidationRunController@verify").
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record VerifyConsolidationRunQuery(Guid RunId) : IQuery<ConsolidationVerificationDto>;

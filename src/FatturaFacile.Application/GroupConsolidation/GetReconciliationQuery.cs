// <copyright file="GetReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Compares the intercompany balances of the current packages.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record GetReconciliationQuery(Guid PerimeterId) : IQuery<ReconciliationDto>;

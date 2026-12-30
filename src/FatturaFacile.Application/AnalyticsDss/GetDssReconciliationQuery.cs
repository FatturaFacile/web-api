// <copyright file="GetDssReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the reconciliation of the analytical figures with the ledger.</summary>
public sealed record GetDssReconciliationQuery : IQuery<DssReconciliationDto>;

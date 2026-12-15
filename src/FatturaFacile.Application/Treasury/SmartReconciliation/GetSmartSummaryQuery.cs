// <copyright file="GetSmartSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Reads the counters of the workbench.</summary>
public sealed record GetSmartSummaryQuery : IQuery<SmartSummaryDto>;

// <copyright file="GetConsolidationRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Reads the report of a consolidation run.</summary>
/// <param name="Id">The run.</param>
public sealed record GetConsolidationRunQuery(Guid Id) : IQuery<ConsolidationReportDto>;

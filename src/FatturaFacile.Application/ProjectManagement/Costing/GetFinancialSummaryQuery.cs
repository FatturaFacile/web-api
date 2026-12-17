// <copyright file="GetFinancialSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The financial figures of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetFinancialSummaryQuery(Guid ProjectId) : IQuery<FinancialSummaryDto?>;

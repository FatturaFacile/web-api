// <copyright file="LedgerUsageRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// The part of a consumption ledger row that budgets and the FinOps summary add up.
/// </summary>
/// <param name="UserId">The user of the call.</param>
/// <param name="DepartmentId">The department of the call.</param>
/// <param name="FeatureCode">The feature of the call.</param>
/// <param name="ModelName">The model of the call.</param>
/// <param name="Currency">The currency of the cost.</param>
/// <param name="InputTokens">The input tokens.</param>
/// <param name="OutputTokens">The output tokens.</param>
/// <param name="TotalTokens">The input and output tokens.</param>
/// <param name="EstimatedCost">The estimated cost.</param>
public sealed record LedgerUsageRow(
    Guid? UserId,
    Guid? DepartmentId,
    string FeatureCode,
    string ModelName,
    string Currency,
    long InputTokens,
    long OutputTokens,
    long TotalTokens,
    decimal EstimatedCost);

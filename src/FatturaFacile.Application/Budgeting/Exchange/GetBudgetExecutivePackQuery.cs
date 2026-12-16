// <copyright file="GetBudgetExecutivePackQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>The executive pack of a version.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="ThroughPeriod">through_period, 1 to 12.</param>
public sealed record GetBudgetExecutivePackQuery(Guid VersionId, string? ThroughPeriod) : IQuery<BudgetFileDto>;

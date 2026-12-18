// <copyright file="WipInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>The figures a work in progress valuation starts from.</summary>
/// <param name="Method">The work in progress method of the baseline budget.</param>
/// <param name="ContractedRevenue">The contracted revenue.</param>
/// <param name="ActualCost">The actual cost.</param>
/// <param name="Eac">The estimate at completion.</param>
/// <param name="BilledToDate">The amount invoiced so far.</param>
/// <param name="IsUltraAnnual">Whether the contract lasts more than a year.</param>
/// <param name="AsOfDate">The valuation date, as sent.</param>
public sealed record WipInput(string Method, decimal ContractedRevenue, decimal ActualCost, decimal Eac, decimal BilledToDate, bool IsUltraAnnual, string AsOfDate);

// <copyright file="ContractBalanceAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// An alert of the balance of a framework agreement.
/// </summary>
/// <param name="Code">The alert: "ceiling_exceeded", "ceiling_near", "minimum_not_met" or "minimum_at_risk".</param>
/// <param name="Severity">The severity: "critical" or "warning".</param>
public sealed record ContractBalanceAlertDto(string Code, string Severity);

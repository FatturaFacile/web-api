// <copyright file="CrmCustomerHealthDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>The health of a customer.</summary>
/// <param name="HealthIndex">The index from 0 to 100.</param>
/// <param name="ChurnRisk">The risk of leaving.</param>
/// <param name="LastInteractionAt">The last interaction.</param>
public sealed record CrmCustomerHealthDto(decimal HealthIndex, string? ChurnRisk, DateTime? LastInteractionAt);

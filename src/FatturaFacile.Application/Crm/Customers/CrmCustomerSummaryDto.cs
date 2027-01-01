// <copyright file="CrmCustomerSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>Everything about a customer in one view.</summary>
/// <param name="Account">The account.</param>
/// <param name="Health">The health.</param>
/// <param name="Kpis">The figures.</param>
public sealed record CrmCustomerSummaryDto(CrmCustomerAccountDto Account, CrmCustomerHealthDto Health, CrmCustomerKpisDto Kpis);

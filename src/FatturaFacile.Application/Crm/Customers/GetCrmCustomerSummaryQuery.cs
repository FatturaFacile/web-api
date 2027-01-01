// <copyright file="GetCrmCustomerSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>Reads the overview of a customer.</summary>
/// <param name="AccountId">The account.</param>
public sealed record GetCrmCustomerSummaryQuery(Guid AccountId) : IQuery<CrmCustomerSummaryDto>;

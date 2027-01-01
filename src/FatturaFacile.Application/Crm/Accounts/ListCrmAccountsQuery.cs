// <copyright file="ListCrmAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Lists the accounts.</summary>
/// <param name="Grid">The grid.</param>
/// <param name="Tier">The tier.</param>
/// <param name="ChurnRisk">The churn risk.</param>
/// <param name="ContactId">The contact id.</param>
/// <param name="Search">The search.</param>
public sealed record ListCrmAccountsQuery(GridRequest Grid, string? Tier, string? ChurnRisk, Guid? ContactId, string? Search) : IQuery<GridResult<CrmAccountDto>>;

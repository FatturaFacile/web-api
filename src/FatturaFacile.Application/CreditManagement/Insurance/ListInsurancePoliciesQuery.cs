// <copyright file="ListInsurancePoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Lists the credit insurance policies, the latest start first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="Status">The status to keep, as sent.</param>
public sealed record ListInsurancePoliciesQuery(GridRequest Grid, string? Status) : IQuery<GridResult<InsurancePolicyDto>>;

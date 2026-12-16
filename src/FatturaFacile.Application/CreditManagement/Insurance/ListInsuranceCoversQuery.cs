// <copyright file="ListInsuranceCoversQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Lists the insurance covers, the latest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="PolicyId">The policy to keep, as sent.</param>
/// <param name="CustomerId">The customer to keep, as sent.</param>
/// <param name="Status">The status to keep, as sent.</param>
public sealed record ListInsuranceCoversQuery(GridRequest Grid, string? PolicyId, string? CustomerId, string? Status) : IQuery<GridResult<InsuranceCoverDto>>;

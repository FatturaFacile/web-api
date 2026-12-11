// <copyright file="ListContractObligationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Lists the obligations and milestones of every contract of the company, soonest due first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListContractObligationsQuery(GridRequest Grid, ContractObligationFilter Filter) : IQuery<GridResult<ContractObligationDto>>;

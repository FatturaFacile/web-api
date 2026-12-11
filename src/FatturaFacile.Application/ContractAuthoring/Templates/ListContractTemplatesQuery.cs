// <copyright file="ListContractTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Lists the contract templates of the active company by name.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListContractTemplatesQuery(GridRequest Grid, ContractTemplateFilter Filter) : IQuery<GridResult<ContractTemplateDto>>;

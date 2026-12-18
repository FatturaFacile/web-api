// <copyright file="ListOvertimeRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Lists the overtime rules by basis and threshold.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListOvertimeRulesQuery(GridRequest Grid) : IRequest<GridResult<OvertimeRuleDto>>;

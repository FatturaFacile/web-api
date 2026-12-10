// <copyright file="ListClmClauseTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Lists the clause templates the active company can use: its own and the global ones.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListClmClauseTemplatesQuery(GridRequest Grid, ClmClauseTemplateFilter Filter) : IQuery<GridResult<ClmClauseTemplateDto>>;

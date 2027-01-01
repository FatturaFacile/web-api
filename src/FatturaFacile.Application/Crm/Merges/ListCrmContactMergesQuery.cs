// <copyright file="ListCrmContactMergesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>Lists the contact merges, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCrmContactMergesQuery(GridRequest Grid) : IQuery<GridResult<CrmContactMergeDto>>;

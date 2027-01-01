// <copyright file="ListCrmPartyLinksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Lists the account to contact link decisions.</summary>
/// <param name="Grid">The grid.</param>
/// <param name="Outcome">The outcome.</param>
public sealed record ListCrmPartyLinksQuery(GridRequest Grid, string? Outcome) : IQuery<GridResult<CrmPartyLinkDto>>;

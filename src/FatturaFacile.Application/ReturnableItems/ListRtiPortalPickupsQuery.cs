// <copyright file="ListRtiPortalPickupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The pickup requests behind a portal link.</summary>
/// <param name="Token">The token.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiPortalPickupsQuery(string Token, int Page, int PerPage) : IQuery<GridPagedResult<RtiPickupDto>>;

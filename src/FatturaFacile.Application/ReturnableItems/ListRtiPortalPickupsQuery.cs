// <copyright file="ListRtiPortalPickupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The pickup requests behind a portal link.</summary>
public sealed record ListRtiPortalPickupsQuery(string Token, int Page, int PerPage) : IQuery<GridPagedResult<RtiPickupDto>>;

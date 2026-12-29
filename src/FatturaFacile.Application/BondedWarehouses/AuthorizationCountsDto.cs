// <copyright file="AuthorizationCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The number of authorizations.
/// </summary>
/// <param name="Total">All.</param>
/// <param name="Active">Active.</param>
public sealed record AuthorizationCountsDto(int Total, int Active);

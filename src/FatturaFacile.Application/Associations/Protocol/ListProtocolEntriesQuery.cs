// <copyright file="ListProtocolEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Lists the protocol, the latest registration first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Year">Only this year; values outside 1900-2200 are ignored.</param>
public sealed record ListProtocolEntriesQuery(GridRequest Grid, int? Year) : IRequest<GridResult<ProtocolEntryDto>>;

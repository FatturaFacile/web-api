// <copyright file="ListEcommerceChannelsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Lists the channels by name, with the grid sort, filter and grouping parameters.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListEcommerceChannelsQuery(GridRequest Grid) : IQuery<GridResult<EcommerceChannelDto>>;

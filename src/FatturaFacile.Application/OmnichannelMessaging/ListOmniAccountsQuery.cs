// <copyright file="ListOmniAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The accounts of the tenant by name.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="ChannelType">Only this channel type.</param>
/// <param name="IsActive">Only active or inactive ones.</param>
public sealed record ListOmniAccountsQuery(GridRequest Grid, string? ChannelType, bool? IsActive) : IRequest<GridResult<OmniAccountDto>>;

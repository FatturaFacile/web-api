// <copyright file="GetEcommerceChannelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Gets a channel.
/// </summary>
/// <param name="Id">The channel.</param>
public sealed record GetEcommerceChannelQuery(Guid Id) : IQuery<EcommerceChannelDto>;

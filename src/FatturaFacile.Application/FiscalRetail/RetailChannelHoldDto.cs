// <copyright file="RetailChannelHoldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The stock held by a channel.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record RetailChannelHoldDto(string Channel, decimal Quantity);

// <copyright file="EbillBillerConnectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>The outcome of a test of the connection of a biller profile.</summary>
/// <param name="Connected">Whether the network answered and accepted the credentials.</param>
/// <param name="Reachable">Whether the network answered.</param>
/// <param name="Authenticated">Whether the network accepted the credentials.</param>
/// <param name="LatencyMs">How long the network took to answer, in milliseconds.</param>
/// <param name="Message">What the network said.</param>
/// <param name="Environment">The environment of the network, when it tells.</param>
public sealed record EbillBillerConnectionDto(bool Connected, bool Reachable, bool Authenticated, int LatencyMs, string Message, string? Environment);

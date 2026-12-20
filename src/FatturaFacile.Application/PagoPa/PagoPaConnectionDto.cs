// <copyright file="PagoPaConnectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>The outcome of a test of the connection of a PagoPA configuration.</summary>
/// <param name="Connected">Whether the services answered and accepted the credentials.</param>
/// <param name="Reachable">Whether the services answered.</param>
/// <param name="Authenticated">Whether the services accepted the credentials.</param>
/// <param name="LatencyMs">How long the services took to answer, in milliseconds.</param>
/// <param name="Message">What the services said.</param>
/// <param name="Environment">The environment of the services, when they tell.</param>
public sealed record PagoPaConnectionDto(bool Connected, bool Reachable, bool Authenticated, int LatencyMs, string Message, string? Environment);

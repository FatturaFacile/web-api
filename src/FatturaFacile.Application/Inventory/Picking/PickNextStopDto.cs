// <copyright file="PickNextStopDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The next stop of a guided pick.
/// </summary>
/// <param name="RemainingStops">The number of stops still pending.</param>
/// <param name="Line">The next stop, or <see langword="null"/> when the list is done.</param>
public sealed record PickNextStopDto(int RemainingStops, PickNextStopLineDto? Line);

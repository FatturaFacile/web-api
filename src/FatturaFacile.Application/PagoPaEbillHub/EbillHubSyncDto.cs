// <copyright file="EbillHubSyncDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>The outcome of reading the state of the open transmissions from the network.</summary>
/// <param name="Checked">How many transmissions were asked about.</param>
/// <param name="Updated">How many of them changed.</param>
/// <param name="Failed">How many could not be read or updated.</param>
public sealed record EbillHubSyncDto(int Checked, int Updated, int Failed);

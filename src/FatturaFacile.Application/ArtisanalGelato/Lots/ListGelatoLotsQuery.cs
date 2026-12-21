// <copyright file="ListGelatoLotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Lists pasteurization and churning lots, newest first, optionally filtered by kind and status.
/// </summary>
/// <param name="Kind">Optional lot kind filter.</param>
/// <param name="Status">Optional lot status filter.</param>
public sealed record ListGelatoLotsQuery(string? Kind, string? Status) : IQuery<IReadOnlyList<GelatoLotDto>>;

// <copyright file="GetGelatoLotGenealogyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Retrieves the full genealogy (raw material consumptions, ancestors and descendants) of a gelato lot.
/// </summary>
/// <param name="LotId">The lot identifier.</param>
public sealed record GetGelatoLotGenealogyQuery(Guid LotId) : IQuery<GelatoLotGenealogyDto>;

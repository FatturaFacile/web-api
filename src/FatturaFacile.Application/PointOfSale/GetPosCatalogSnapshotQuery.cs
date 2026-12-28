// <copyright file="GetPosCatalogSnapshotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The offline catalog of a till.</summary>
/// <param name="PosTerminalId">The till.</param>
public sealed record GetPosCatalogSnapshotQuery(Guid? PosTerminalId) : IRequest<PosCatalogSnapshotDto>;

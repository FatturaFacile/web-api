// <copyright file="GetCurrentPosSessionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The shift holding a till, if any.</summary>
/// <param name="PosTerminalId">The till.</param>
public sealed record GetCurrentPosSessionQuery(Guid? PosTerminalId) : IRequest<PosSessionDto?>;

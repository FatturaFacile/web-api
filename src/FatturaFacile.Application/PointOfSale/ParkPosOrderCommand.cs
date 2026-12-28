// <copyright file="ParkPosOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Puts a cart aside, replacing the parked cart with the same client key.</summary>
public sealed record ParkPosOrderCommand : PosOrderInput, IRequest<PosOrderDto>;

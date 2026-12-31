// <copyright file="CompletePosOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Checks a cart out, once per client key.</summary>
public sealed record CompletePosOrderCommand : PosOrderInput, IRequest<PosOrderResult>;

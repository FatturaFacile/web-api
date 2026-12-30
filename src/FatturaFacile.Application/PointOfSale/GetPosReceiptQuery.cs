// <copyright file="GetPosReceiptQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Gets the print payload of an order.</summary>
/// <param name="Id">The order.</param>
public sealed record GetPosReceiptQuery(Guid Id) : IRequest<PosReceiptDto>;

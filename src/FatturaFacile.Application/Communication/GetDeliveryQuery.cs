// <copyright file="GetDeliveryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Shows one delivery attempt.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetDeliveryQuery(Guid Id) : IRequest<DeliveryLogDto>;

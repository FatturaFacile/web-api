// <copyright file="GetDeliveryProofQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Deliveries;

/// <summary>Reads the delivery proof of a document.</summary>
/// <param name="Id">The delivery.</param>
public sealed record GetDeliveryProofQuery(Guid Id) : IRequest<DeliveryProofDto>;

// <copyright file="LookupPosLoyaltyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Looks the loyalty points of a customer up.</summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="PosTerminalId">The till whose point value applies.</param>
public sealed record LookupPosLoyaltyCommand(Guid? CustomerId, Guid? PosTerminalId) : IRequest<PosLoyaltyDto>;

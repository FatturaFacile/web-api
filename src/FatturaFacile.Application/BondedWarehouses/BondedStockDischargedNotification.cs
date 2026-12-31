// <copyright file="BondedStockDischargedNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Bonded stock was discharged and the guarantee share was released.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="DischargeType">The discharge type.</param>
/// <param name="MovementIds">The movements.</param>
/// <param name="CguReleased">The guarantee released.</param>
public sealed record BondedStockDischargedNotification(Guid AuthorizationId, string DischargeType, IReadOnlyList<Guid> MovementIds, decimal CguReleased) : INotification;

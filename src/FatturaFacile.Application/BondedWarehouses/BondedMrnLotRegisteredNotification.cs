// <copyright file="BondedMrnLotRegisteredNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Goods entered a customs warehouse under an MRN and the guarantee was engaged.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="MrnNumber">The MRN.</param>
/// <param name="CguEngaged">The guarantee engaged.</param>
public sealed record BondedMrnLotRegisteredNotification(Guid LotId, Guid AuthorizationId, string MrnNumber, decimal CguEngaged) : INotification;

// <copyright file="OpenPosSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Opens a shift with the counted cash float.</summary>
/// <param name="PosTerminalId">The till.</param>
/// <param name="OpeningCashFloat">The cash in the drawer.</param>
/// <param name="ClientOfflineUuid">The client key; a repeated key returns the shift already opened.</param>
public sealed record OpenPosSessionCommand(Guid? PosTerminalId, decimal? OpeningCashFloat, Guid? ClientOfflineUuid) : IRequest<PosSessionDto>;

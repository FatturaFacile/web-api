// <copyright file="ConfirmedMrnLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The lot registered from a proposal.
/// </summary>
/// <param name="MrnLotId">The lot.</param>
/// <param name="MrnNumber">The MRN.</param>
/// <param name="MrnItemNumber">The item.</param>
public sealed record ConfirmedMrnLotDto(Guid MrnLotId, string MrnNumber, int MrnItemNumber);

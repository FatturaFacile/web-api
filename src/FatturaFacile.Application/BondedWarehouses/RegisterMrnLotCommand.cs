// <copyright file="RegisterMrnLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Registers the entry of goods under an MRN and engages the guarantee.
/// </summary>
/// <param name="Lot">The entry.</param>
public sealed record RegisterMrnLotCommand(BondedMrnLotInput Lot) : ICommand<MrnLotDto>;

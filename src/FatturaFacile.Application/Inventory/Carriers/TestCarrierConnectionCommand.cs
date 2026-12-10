// <copyright file="TestCarrierConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Logs in with the stored credentials of a carrier. A carrier that refuses them or cannot be reached fails with a 502; a driver
/// without an API has nothing to prove.
/// </summary>
/// <param name="Id">The carrier.</param>
public sealed record TestCarrierConnectionCommand(Guid Id) : ICommand<CarrierConnectionDto>;

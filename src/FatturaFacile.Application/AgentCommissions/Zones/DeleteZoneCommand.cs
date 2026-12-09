// <copyright file="DeleteZoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Deletes a commission zone; the rules that used it lose the zone and are deactivated.
/// </summary>
/// <param name="Id">The zone.</param>
public sealed record DeleteZoneCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

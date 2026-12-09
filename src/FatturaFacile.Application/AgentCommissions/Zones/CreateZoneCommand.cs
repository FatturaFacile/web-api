// <copyright file="CreateZoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Creates a commission zone.
/// </summary>
public sealed record CreateZoneCommand : ZoneFields, ICommand<ZoneDto>, ITransactionalRequest;

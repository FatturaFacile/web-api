// <copyright file="SetConnectorMaintenanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Declares or ends maintenance.</summary>
/// <param name="Key">The connector.</param>
/// <param name="Maintenance">Whether it is under maintenance.</param>
/// <param name="Message">The announcement.</param>
public sealed record SetConnectorMaintenanceCommand(string Key, bool? Maintenance, string? Message) : IRequest<ConnectorDto>;

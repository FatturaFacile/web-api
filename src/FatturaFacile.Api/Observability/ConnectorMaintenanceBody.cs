// <copyright file="ConnectorMaintenanceBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Observability;

/// <summary>The maintenance of a connector.</summary>
/// <param name="Maintenance">Whether it is under maintenance.</param>
/// <param name="Message">The announcement.</param>
public sealed record ConnectorMaintenanceBody(bool? Maintenance, string? Message);

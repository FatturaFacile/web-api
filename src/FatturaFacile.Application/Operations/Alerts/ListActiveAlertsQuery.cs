// <copyright file="ListActiveAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Lists the alerts in force, most severe first ("GET /api/v1/alerts/active"): the global ones plus, when a known
/// target is given, those attached to it.
/// </summary>
/// <param name="AlertableType">The target alias, when any.</param>
/// <param name="AlertableId">The raw target identifier, when any.</param>
public sealed record ListActiveAlertsQuery(string? AlertableType = null, string? AlertableId = null) : IQuery<IReadOnlyList<AlertDto>>;

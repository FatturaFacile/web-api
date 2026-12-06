// <copyright file="ListActiveBreachCountdownQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Lists the incidents whose authority notification is still pending, closest deadline first ("GET
/// /api/v1/privacy/breaches/active-countdown").
/// </summary>
public sealed record ListActiveBreachCountdownQuery : IQuery<IReadOnlyList<DataBreachIncidentDto>>;

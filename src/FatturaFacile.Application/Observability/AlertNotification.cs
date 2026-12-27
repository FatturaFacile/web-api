// <copyright file="AlertNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>What is sent to the channels of a rule.</summary>
/// <param name="Event">"opened", "reminder" or "resolved".</param>
/// <param name="Incident">The incident.</param>
public sealed record AlertNotification(string Event, AlertIncidentDto Incident);

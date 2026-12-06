// <copyright file="GetBreachNotificationDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Gets the pre-filled notification draft of an incident ("GET /api/v1/privacy/breaches/{id}/notification-dossier").
/// </summary>
/// <param name="Id">The incident identifier.</param>
public sealed record GetBreachNotificationDossierQuery(Guid Id) : IQuery<BreachDossierDto>;

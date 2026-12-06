// <copyright file="GetAlertQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Gets an alert ("GET /api/v1/alerts/{id}").
/// </summary>
/// <param name="Id">The alert identifier.</param>
public sealed record GetAlertQuery(Guid Id) : IQuery<AlertDto>;

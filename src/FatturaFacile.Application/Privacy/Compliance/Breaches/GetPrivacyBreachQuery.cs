// <copyright file="GetPrivacyBreachQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Gets a personal data breach ("GET /api/v1/settings/privacy/breaches/{id}").
/// </summary>
/// <param name="Id">The breach identifier.</param>
public sealed record GetPrivacyBreachQuery(Guid Id) : IQuery<PrivacyDataBreachDto>;

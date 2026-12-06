// <copyright file="ListPrivacyBreachesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Lists the personal data breaches of the tenant, most recently discovered first ("GET /api/v1/settings/privacy/breaches").
/// </summary>
public sealed record ListPrivacyBreachesQuery : IQuery<IReadOnlyList<PrivacyDataBreachDto>>;

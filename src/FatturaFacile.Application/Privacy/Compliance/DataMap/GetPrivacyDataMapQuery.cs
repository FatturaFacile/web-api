// <copyright file="GetPrivacyDataMapQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.DataMap;

/// <summary>
/// Builds the map of the personal data of the company ("GET /api/v1/settings/privacy/data-map").
/// </summary>
/// <param name="Scan">Whether to look for unregistered tables (this API has no schema to scan, so the list is empty).</param>
public sealed record GetPrivacyDataMapQuery(bool Scan) : IQuery<PrivacyDataMapDto>;

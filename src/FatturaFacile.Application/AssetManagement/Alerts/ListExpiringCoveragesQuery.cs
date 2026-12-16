// <copyright file="ListExpiringCoveragesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Alerts;

/// <summary>Lists the assets whose warranty or insurance expires within a horizon.</summary>
/// <param name="Days">The horizon in days (30 by default, between 1 and 365).</param>
/// <param name="Expired">Whether the already expired coverages are listed too.</param>
public sealed record ListExpiringCoveragesQuery(string? Days, string? Expired) : IQuery<IReadOnlyList<ExpiringCoverageDto>>;

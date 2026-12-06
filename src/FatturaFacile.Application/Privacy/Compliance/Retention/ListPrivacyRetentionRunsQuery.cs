// <copyright file="ListPrivacyRetentionRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Lists the latest 200 retention runs, newest first ("GET /api/v1/settings/privacy/retention-runs").
/// </summary>
public sealed record ListPrivacyRetentionRunsQuery : IQuery<IReadOnlyList<PrivacyRetentionRunDto>>;

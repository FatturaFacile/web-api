// <copyright file="ListPrivacyRetentionPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Lists the retention policies and the tables that can have one ("GET /api/v1/settings/privacy/retention-policies").
/// </summary>
public sealed record ListPrivacyRetentionPoliciesQuery : IQuery<PrivacyRetentionPoliciesDto>;

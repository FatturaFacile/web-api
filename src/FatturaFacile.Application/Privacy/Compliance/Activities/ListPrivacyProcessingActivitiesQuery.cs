// <copyright file="ListPrivacyProcessingActivitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Activities;

/// <summary>
/// Lists the processing activities, by title ("GET /api/v1/settings/privacy/processing-activities").
/// </summary>
public sealed record ListPrivacyProcessingActivitiesQuery : IQuery<IReadOnlyList<PrivacyProcessingActivityDto>>;

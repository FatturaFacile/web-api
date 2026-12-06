// <copyright file="ReportPrivacyBreachCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Reports a personal data breach, with the 72 hour notification deadline ("POST /api/v1/settings/privacy/breaches").
/// </summary>
/// <param name="Title">The title.</param>
/// <param name="Severity">The severity ("low", "medium", "high" or "critical").</param>
/// <param name="DiscoveredAt">When the breach was discovered, now when <see langword="null"/>.</param>
/// <param name="AffectedRecordsCount">The affected records.</param>
/// <param name="AffectedSubjectsCount">The affected data subjects.</param>
/// <param name="Description">The description.</param>
/// <param name="DataCategories">The categories of the affected data.</param>
/// <param name="LikelyConsequences">The likely consequences.</param>
/// <param name="MitigationMeasures">The mitigation measures.</param>
public sealed record ReportPrivacyBreachCommand(
    string? Title,
    string? Severity,
    DateTime? DiscoveredAt,
    int? AffectedRecordsCount,
    int? AffectedSubjectsCount,
    string? Description,
    IReadOnlyList<string>? DataCategories,
    string? LikelyConsequences,
    string? MitigationMeasures) : ICommand<PrivacyDataBreachDto>, ITransactionalRequest;

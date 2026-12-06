// <copyright file="CreatePrivacyProcessingActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Activities;

/// <summary>
/// Registers a processing activity, version 1 ("POST /api/v1/settings/privacy/processing-activities").
/// </summary>
/// <param name="Title">The title.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="LegalBasis">The legal basis.</param>
/// <param name="DataCategories">The categories of processed data.</param>
/// <param name="SubjectCategories">The categories of data subjects.</param>
/// <param name="Recipients">The recipients.</param>
/// <param name="CrossBorderCountries">The countries the data are transferred to.</param>
/// <param name="TransferSafeguards">The safeguards of the transfers.</param>
/// <param name="RetentionPeriod">The retention period.</param>
/// <param name="SecurityMeasures">The security measures.</param>
/// <param name="Status">"active" (default) or "archived".</param>
public sealed record CreatePrivacyProcessingActivityCommand(
    string? Title,
    string? Purpose,
    string? LegalBasis,
    IReadOnlyList<string>? DataCategories,
    IReadOnlyList<string>? SubjectCategories,
    IReadOnlyList<string>? Recipients,
    IReadOnlyList<string>? CrossBorderCountries,
    string? TransferSafeguards,
    string? RetentionPeriod,
    string? SecurityMeasures,
    string? Status) : ICommand<PrivacyProcessingActivityDto>, ITransactionalRequest;

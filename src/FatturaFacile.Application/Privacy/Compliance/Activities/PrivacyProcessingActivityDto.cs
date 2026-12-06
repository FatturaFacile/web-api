// <copyright file="PrivacyProcessingActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Activities;

/// <summary>
/// An entry of the record of processing activities as exposed by the API.
/// </summary>
/// <param name="Id">The activity identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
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
/// <param name="Status">The status.</param>
/// <param name="Version">The version.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PrivacyProcessingActivityDto(
    Guid Id,
    Guid? TenantId,
    string Title,
    string Purpose,
    string LegalBasis,
    IReadOnlyList<string> DataCategories,
    IReadOnlyList<string> SubjectCategories,
    IReadOnlyList<string>? Recipients,
    IReadOnlyList<string>? CrossBorderCountries,
    string? TransferSafeguards,
    string RetentionPeriod,
    string? SecurityMeasures,
    string Status,
    int Version,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);

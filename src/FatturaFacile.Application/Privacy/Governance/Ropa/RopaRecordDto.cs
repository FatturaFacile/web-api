// <copyright file="RopaRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// A record of processing activities entry.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="ActivityCode">The activity code.</param>
/// <param name="ActivityName">The activity name.</param>
/// <param name="Purpose">The purpose of the processing.</param>
/// <param name="LegalBasis">The legal basis.</param>
/// <param name="DataSubjectCategories">The categories of data subjects.</param>
/// <param name="PersonalDataCategories">The categories of personal data.</param>
/// <param name="RecipientCategories">The categories of recipients.</param>
/// <param name="CrossBorderTransfers">The transfers to other countries.</param>
/// <param name="TechnicalOrganizationalMeasures">The technical and organizational measures.</param>
/// <param name="RetentionPeriodMonths">The retention period, in months.</param>
/// <param name="RetentionLegalReference">The legal reference of the retention period.</param>
/// <param name="IsActive">Whether the activity is active.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record RopaRecordDto(
    Guid Id,
    Guid? TenantId,
    string ActivityCode,
    string ActivityName,
    string Purpose,
    string LegalBasis,
    IReadOnlyList<string> DataSubjectCategories,
    IReadOnlyList<string> PersonalDataCategories,
    IReadOnlyList<string> RecipientCategories,
    IReadOnlyList<RopaCrossBorderTransfer> CrossBorderTransfers,
    IReadOnlyList<string> TechnicalOrganizationalMeasures,
    int RetentionPeriodMonths,
    string? RetentionLegalReference,
    bool IsActive,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);

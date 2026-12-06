// <copyright file="RopaTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// A default processing activity of the template catalogue.
/// </summary>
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
public sealed record RopaTemplate(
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
    string? RetentionLegalReference);

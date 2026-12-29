// <copyright file="ProcessingActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>A version of a processing activity.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="FamilyId">The identifier shared by the versions.</param>
/// <param name="Version">The version number.</param>
/// <param name="Status">The status.</param>
/// <param name="PreviousVersionId">The version it was copied from.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="DataSubjects">The categories of data subjects.</param>
/// <param name="DataCategories">The categories of data.</param>
/// <param name="SpecialCategories">Whether special categories are processed.</param>
/// <param name="Purposes">The purposes.</param>
/// <param name="LegalBases">The legal bases.</param>
/// <param name="CollectionMethods">How the data are collected.</param>
/// <param name="Storage">Where the data are stored.</param>
/// <param name="Retention">The retention period.</param>
/// <param name="Recipients">The recipients.</param>
/// <param name="TransfersOutsideEu">The transfers outside the European Union.</param>
/// <param name="SecurityMeasures">The security measures.</param>
/// <param name="EndOfProcessing">What happens at the end.</param>
/// <param name="FinalizedAt">When it became final.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
public sealed record ProcessingActivityDto(
    Guid Id,
    Guid FamilyId,
    int Version,
    string Status,
    Guid? PreviousVersionId,
    string Name,
    string? Description,
    IReadOnlyList<string>? DataSubjects,
    IReadOnlyList<string>? DataCategories,
    bool SpecialCategories,
    IReadOnlyList<string>? Purposes,
    IReadOnlyList<string>? LegalBases,
    IReadOnlyList<string>? CollectionMethods,
    string? Storage,
    string Retention,
    IReadOnlyList<string>? Recipients,
    string? TransfersOutsideEu,
    string? SecurityMeasures,
    string? EndOfProcessing,
    DateTime? FinalizedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

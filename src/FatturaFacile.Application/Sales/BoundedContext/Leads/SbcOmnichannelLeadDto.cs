// <copyright file="SbcOmnichannelLeadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Leads;

/// <summary>
/// A omnichannel lead, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DuplicateOfId">The duplicate of identifier.</param>
/// <param name="ConvertedDossierId">The converted dossier identifier.</param>
/// <param name="LeadCode">The lead code.</param>
/// <param name="SourceChannel">The source channel.</param>
/// <param name="FullName">The full name.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Country">The country.</param>
/// <param name="FiscalIdentifier">The fiscal identifier.</param>
/// <param name="DedupHash">The dedup hash.</param>
/// <param name="IsDuplicate">The is duplicate.</param>
/// <param name="DemographicScore">The demographic score.</param>
/// <param name="BehavioralScore">The behavioral score.</param>
/// <param name="FirmographicScore">The firmographic score.</param>
/// <param name="TotalScore">The total score.</param>
/// <param name="LifecycleStage">The lifecycle stage.</param>
/// <param name="AssignedRepName">The assigned rep name.</param>
/// <param name="AssignedTerritory">The assigned territory.</param>
/// <param name="RoutingRuleApplied">The routing rule applied.</param>
/// <param name="UtmMetadata">The UTM metadata.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcOmnichannelLeadDto(
    Guid Id,
    Guid? TenantId,
    Guid? DuplicateOfId,
    Guid? ConvertedDossierId,
    string LeadCode,
    string SourceChannel,
    string FullName,
    string? CompanyName,
    string? Email,
    string? Phone,
    string Country,
    string? FiscalIdentifier,
    string DedupHash,
    bool IsDuplicate,
    int DemographicScore,
    int BehavioralScore,
    int FirmographicScore,
    int TotalScore,
    string LifecycleStage,
    string? AssignedRepName,
    string? AssignedTerritory,
    string? RoutingRuleApplied,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? UtmMetadata,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

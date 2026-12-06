// <copyright file="SbcPublicPrivateTenderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Tenders;

/// <summary>
/// A public or private tender, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="ConvertedOrderId">The converted order identifier.</param>
/// <param name="TenderCode">The tender code.</param>
/// <param name="Title">The title.</param>
/// <param name="ProcurementFramework">The procurement framework.</param>
/// <param name="ContractingAuthority">The contracting authority.</param>
/// <param name="CigCode">The CIG code.</param>
/// <param name="CupCode">The CUP code.</param>
/// <param name="SoaCategory">The SOA category.</param>
/// <param name="EdgueStatus">The eDGUE status.</param>
/// <param name="FvoePassoeRef">The FVOE PASSOE ref.</param>
/// <param name="QualificationVault">The qualification vault.</param>
/// <param name="AdminEnvelopeStatus">The admin envelope status.</param>
/// <param name="TechnicalEnvelopeScore">The technical envelope score.</param>
/// <param name="EconomicEnvelopeScore">The economic envelope score.</param>
/// <param name="TotalAwardScore">The total award score.</param>
/// <param name="BidAmount">The bid amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PipelineStage">The pipeline stage.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcPublicPrivateTenderDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? ConvertedOrderId,
    string TenderCode,
    string Title,
    string ProcurementFramework,
    string ContractingAuthority,
    string? CigCode,
    string? CupCode,
    string? SoaCategory,
    string EdgueStatus,
    string? FvoePassoeRef,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? QualificationVault,
    string AdminEnvelopeStatus,
    [property: FixedScaleDecimal(2)] decimal TechnicalEnvelopeScore,
    [property: FixedScaleDecimal(2)] decimal EconomicEnvelopeScore,
    [property: FixedScaleDecimal(2)] decimal TotalAwardScore,
    [property: FixedScaleDecimal(2)] decimal BidAmount,
    string Currency,
    string PipelineStage,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

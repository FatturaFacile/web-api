// <copyright file="FreeTradeAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.TradeAgreements;

/// <summary>
/// A free trade agreement as exposed by the API (Laravel "FreeTradeAgreementResource").
/// </summary>
/// <param name="Id">The agreement identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The names by locale.</param>
/// <param name="PartnerCountries">The ISO 3166-1 alpha-2 codes of the partner countries.</param>
/// <param name="ValueThresholdEur">The value threshold in euro.</param>
/// <param name="ValueThresholdChf">The value threshold in Swiss francs.</param>
/// <param name="ProofTypes">The accepted proofs of origin.</param>
/// <param name="SupportsApprovedExporter">Whether approved exporters are recognized.</param>
/// <param name="SupportsRex">Whether REX registered exporters are recognized.</param>
/// <param name="DeclarationTemplates">The declaration texts by locale for exporters with an authorization.</param>
/// <param name="DeclarationTemplatesNoAuth">The declaration texts by locale for exporters without an authorization.</param>
/// <param name="Notes">The free notes.</param>
/// <param name="IsActive">Whether the agreement is in use.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
public sealed record FreeTradeAgreementDto(
    Guid Id,
    string Code,
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyList<string> PartnerCountries,
    decimal? ValueThresholdEur,
    decimal? ValueThresholdChf,
    IReadOnlyList<string> ProofTypes,
    bool SupportsApprovedExporter,
    bool SupportsRex,
    IReadOnlyDictionary<string, string> DeclarationTemplates,
    IReadOnlyDictionary<string, string> DeclarationTemplatesNoAuth,
    string? Notes,
    bool IsActive,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

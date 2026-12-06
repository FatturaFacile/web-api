// <copyright file="SbcPublicPrivateTender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A public or private tender of the sales bounded context (table "sbc_public_private_tenders").
/// </summary>
public sealed class SbcPublicPrivateTender : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The pipeline stage of a tender converted to a contract.
    /// </summary>
    public const string StageContractConverted = "contract_converted";

    private Guid? _convertedOrderId;
    private string _pipelineStage = string.Empty;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the converted order identifier.
    /// </summary>
    public Guid? ConvertedOrderId
    {
        get => _convertedOrderId;
        init => _convertedOrderId = value;
    }

    /// <summary>
    /// Gets the tender code.
    /// </summary>
    public string TenderCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the procurement framework.
    /// </summary>
    public string ProcurementFramework { get; init; } = string.Empty;

    /// <summary>
    /// Gets the contracting authority.
    /// </summary>
    public string ContractingAuthority { get; init; } = string.Empty;

    /// <summary>
    /// Gets the CIG code.
    /// </summary>
    public string? CigCode { get; init; }

    /// <summary>
    /// Gets the CUP code.
    /// </summary>
    public string? CupCode { get; init; }

    /// <summary>
    /// Gets the SOA category.
    /// </summary>
    public string? SoaCategory { get; init; }

    /// <summary>
    /// Gets the eDGUE status.
    /// </summary>
    public string EdgueStatus { get; init; } = string.Empty;

    /// <summary>
    /// Gets the FVOE PASSOE ref.
    /// </summary>
    public string? FvoePassoeRef { get; init; }

    /// <summary>
    /// Gets the qualification vault.
    /// </summary>
    public string? QualificationVault { get; init; }

    /// <summary>
    /// Gets the admin envelope status.
    /// </summary>
    public string AdminEnvelopeStatus { get; init; } = string.Empty;

    /// <summary>
    /// Gets the technical envelope score.
    /// </summary>
    public decimal TechnicalEnvelopeScore { get; init; }

    /// <summary>
    /// Gets the economic envelope score.
    /// </summary>
    public decimal EconomicEnvelopeScore { get; init; }

    /// <summary>
    /// Gets the total award score.
    /// </summary>
    public decimal TotalAwardScore { get; init; }

    /// <summary>
    /// Gets the bid amount.
    /// </summary>
    public decimal BidAmount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the pipeline stage.
    /// </summary>
    public string PipelineStage
    {
        get => _pipelineStage;
        init => _pipelineStage = value;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the framework agreement the awarded tender was converted to.
    /// </summary>
    /// <param name="orderId">The framework agreement.</param>
    public void ConvertToContract(Guid orderId)
    {
        _convertedOrderId = orderId;
        _pipelineStage = StageContractConverted;
    }
}

// <copyright file="StorePublicPrivateTenderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Tenders;

/// <summary>
/// Submits a public or private tender bid ("POST /api/v1/sales-bounded-context/tenders").
/// </summary>
public sealed record StorePublicPrivateTenderCommand : ICommand<SbcPublicPrivateTenderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the tender code.
    /// </summary>
    public Optional<string?> TenderCode { get; init; }

    /// <summary>
    /// Gets the title (required).
    /// </summary>
    public Optional<string?> Title { get; init; }

    /// <summary>
    /// Gets the procurement framework (required).
    /// </summary>
    public Optional<string?> ProcurementFramework { get; init; }

    /// <summary>
    /// Gets the contracting authority (required).
    /// </summary>
    public Optional<string?> ContractingAuthority { get; init; }

    /// <summary>
    /// Gets the CIG code.
    /// </summary>
    public Optional<string?> CigCode { get; init; }

    /// <summary>
    /// Gets the CUP code.
    /// </summary>
    public Optional<string?> CupCode { get; init; }

    /// <summary>
    /// Gets the SOA category.
    /// </summary>
    public Optional<string?> SoaCategory { get; init; }

    /// <summary>
    /// Gets the eDGUE status.
    /// </summary>
    public Optional<string?> EdgueStatus { get; init; }

    /// <summary>
    /// Gets the FVOE PASSOE ref.
    /// </summary>
    public Optional<string?> FvoePassoeRef { get; init; }

    /// <summary>
    /// Gets the qualification vault.
    /// </summary>
    public Optional<JsonElement?> QualificationVault { get; init; }

    /// <summary>
    /// Gets the admin envelope status.
    /// </summary>
    public Optional<string?> AdminEnvelopeStatus { get; init; }

    /// <summary>
    /// Gets the technical envelope score.
    /// </summary>
    public Optional<decimal?> TechnicalEnvelopeScore { get; init; }

    /// <summary>
    /// Gets the economic envelope score.
    /// </summary>
    public Optional<decimal?> EconomicEnvelopeScore { get; init; }

    /// <summary>
    /// Gets the bid amount (required).
    /// </summary>
    public Optional<decimal?> BidAmount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the pipeline stage.
    /// </summary>
    public Optional<string?> PipelineStage { get; init; }
}

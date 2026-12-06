// <copyright file="SaveFreeTradeAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.TradeAgreements;

/// <summary>
/// Creates a free trade agreement ("POST /api/v1/catalog/free-trade-agreements") or updates the supplied fields of
/// one ("PUT|PATCH /api/v1/catalog/free-trade-agreements/{id}"), like Laravel "StoreFreeTradeAgreementRequest".
/// </summary>
/// <param name="Id">The agreement to update, or <see langword="null"/> to create one.</param>
public sealed record SaveFreeTradeAgreementCommand(Guid? Id = null) : ICommand<FreeTradeAgreementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code (required on creation, at most 255 characters, unique among all rows).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the names by locale (required on creation, at least one entry).
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Name { get; init; }

    /// <summary>
    /// Gets the partner countries: at least two codes of two uppercase letters (required on creation).
    /// </summary>
    public Optional<IReadOnlyList<string>?> PartnerCountries { get; init; }

    /// <summary>
    /// Gets the value threshold in euro (not negative).
    /// </summary>
    public Optional<decimal?> ValueThresholdEur { get; init; }

    /// <summary>
    /// Gets the value threshold in Swiss francs (not negative).
    /// </summary>
    public Optional<decimal?> ValueThresholdChf { get; init; }

    /// <summary>
    /// Gets the accepted proofs of origin: at least one, each at most 50 characters (required on creation).
    /// </summary>
    public Optional<IReadOnlyList<string>?> ProofTypes { get; init; }

    /// <summary>
    /// Gets a value indicating whether approved exporters are recognized.
    /// </summary>
    public Optional<bool?> SupportsApprovedExporter { get; init; }

    /// <summary>
    /// Gets a value indicating whether REX registered exporters are recognized.
    /// </summary>
    public Optional<bool?> SupportsRex { get; init; }

    /// <summary>
    /// Gets the declaration texts by locale for exporters with an authorization (required on creation).
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> DeclarationTemplates { get; init; }

    /// <summary>
    /// Gets the declaration texts by locale for exporters without an authorization (required on creation).
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> DeclarationTemplatesNoAuth { get; init; }

    /// <summary>
    /// Gets the free notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets a value indicating whether the agreement is in use.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}

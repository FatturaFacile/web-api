// <copyright file="UpdateGroupCompanyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Companies;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Changes a company; a field that is not sent keeps its value.</summary>
public sealed record UpdateGroupCompanyCommand : ICommand<CompanyDto>, ITransactionalRequest
{
    /// <summary>Gets the company.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the legal name.</summary>
    public Optional<string?> LegalName { get; init; }

    /// <summary>Gets the trade name.</summary>
    public Optional<string?> TradeName { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>Gets the tax code.</summary>
    public Optional<string?> TaxCode { get; init; }

    /// <summary>Gets the parent company; <see langword="null"/> detaches the company.</summary>
    public Optional<Guid?> ParentCompanyId { get; init; }

    /// <summary>Gets the consolidation method.</summary>
    public Optional<string?> ConsolidationMethod { get; init; }

    /// <summary>Gets the owned percentage.</summary>
    public Optional<decimal?> OwnershipPercentage { get; init; }

    /// <summary>Gets whether master data is shared.</summary>
    public Optional<bool?> SharesMasterData { get; init; }

    /// <summary>Gets whether the company is active.</summary>
    public Optional<bool?> IsActive { get; init; }
}
